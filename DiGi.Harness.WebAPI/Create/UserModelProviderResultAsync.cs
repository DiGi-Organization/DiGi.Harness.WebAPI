using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Opens one of a user's connections for one use: reads it and its sealed key from the user service, opens the key and builds the provider. A key sealed with an older server secret is sealed again with the newest one.
        /// <para>Only a connection to a cloud service on the list of <paramref name="userProviders"/> can be opened.</para>
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="userWebAPIUri">The base address of the user service.</param>
        /// <param name="harnessUser">The signed-in user.</param>
        /// <param name="id">The connection.</param>
        /// <param name="userProviders">The services a user may connect.</param>
        /// <param name="modelKeySecrets">The server secrets that open the keys, or null when the server has none.</param>
        /// <param name="cancellationToken">The token that cancels the requests.</param>
        /// <returns>The provider, or the status, reason and message to answer with.</returns>
        public static async Task<UserModelProviderResult> UserModelProviderResultAsync(this HttpClient? httpClient, Uri? userWebAPIUri, HarnessUser? harnessUser, Guid id, IEnumerable<UserProvider>? userProviders, ModelKeySecrets? modelKeySecrets, CancellationToken cancellationToken = default)
        {
            if (harnessUser is null)
            {
                return new UserModelProviderResult(null, StatusCodes.Status401Unauthorized, null, null);
            }

            UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, harnessUser.Credential, HttpMethod.Get, "user/models", null, cancellationToken).ConfigureAwait(false);
            if (userWebAPIResult.JsonNode is not JsonArray jsonArray)
            {
                return userWebAPIResult.StatusCode == StatusCodes.Status401Unauthorized
                    ? new UserModelProviderResult(null, StatusCodes.Status401Unauthorized, null, null)
                    : new UserModelProviderResult(null, StatusCodes.Status503ServiceUnavailable, "Unavailable", "Your models could not be read. Try again.");
            }

            JsonObject? jsonObject_Model = jsonArray.OfType<JsonObject>().FirstOrDefault(x => Guid.TryParse((x["Id"] as JsonValue)?.ToString(), out Guid id_Temp) && id_Temp == id);
            if (jsonObject_Model is null)
            {
                return new UserModelProviderResult(null, StatusCodes.Status404NotFound, "NotFound", "This model is no longer in your list.");
            }

            // UserModelKind.Cloud; a model on a computer is reached another way (DiGi-Organization/DiGi.Node#25).
            if ((jsonObject_Model["Kind"] as JsonValue)?.TryGetValue(out int kind) != true || kind != 1)
            {
                return new UserModelProviderResult(null, StatusCodes.Status409Conflict, "NotCloud", "A model on a computer cannot be used here yet.");
            }

            string? service = (jsonObject_Model["Provider"] as JsonValue)?.ToString();
            UserProvider? userProvider = userProviders?.FirstOrDefault(x => string.Equals(x?.Name, service, StringComparison.Ordinal));
            if (userProvider is null)
            {
                return new UserModelProviderResult(null, StatusCodes.Status409Conflict, "ServiceRemoved", "This service is no longer offered.");
            }

            UserWebAPIResult userWebAPIResult_Key = await httpClient.SendUserWebAPIAsync(userWebAPIUri, harnessUser.Credential, HttpMethod.Get, string.Concat("user/models/", id.ToString("D"), "/secret"), null, cancellationToken).ConfigureAwait(false);
            if (userWebAPIResult_Key.JsonNode is not JsonObject jsonObject_Key)
            {
                return userWebAPIResult_Key.StatusCode == StatusCodes.Status404NotFound
                    ? new UserModelProviderResult(null, StatusCodes.Status404NotFound, "NotFound", "This model is no longer in your list.")
                    : new UserModelProviderResult(null, StatusCodes.Status503ServiceUnavailable, "Unavailable", "The key of this model could not be read. Try again.");
            }

            if (modelKeySecrets is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the server has no secrets for the users' keys; the connection {Id} cannot be opened.", id);
                return new UserModelProviderResult(null, StatusCodes.Status503ServiceUnavailable, "Unavailable", "Own models are not set up on this server.");
            }

            string? encrypted = (jsonObject_Key["Encrypted"] as JsonValue)?.ToString();
            string? nonce = (jsonObject_Key["Nonce"] as JsonValue)?.ToString();
            int version = (jsonObject_Key["Version"] as JsonValue)?.TryGetValue(out int version_Temp) == true ? version_Temp : 0;
            if (!modelKeySecrets.TryDecryptModelKey(encrypted, nonce, version, harnessUser.Id, id, service, out string? key))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the key of the connection {Id} to {Service} does not open.", id, service ?? string.Empty);
                return new UserModelProviderResult(null, StatusCodes.Status409Conflict, "KeyUnreadable", "The stored key cannot be read. Enter it again.");
            }

            await httpClient.RenewModelKeyAsync(userWebAPIUri, harnessUser, id, modelKeySecrets, version, service, key, cancellationToken).ConfigureAwait(false);

            // UserModelTestResult.ChatOnly
            bool isChatOnly = (jsonObject_Model["TestResult"] as JsonValue)?.TryGetValue(out int testResult) == true && testResult == 2;

            ProviderConfiguration? providerConfiguration = userProvider.ProviderConfiguration(string.Concat(Constants.Default.OwnModelPrefix, id.ToString("D")), (jsonObject_Model["Model"] as JsonValue)?.ToString(), key);
            return providerConfiguration is null
                ? new UserModelProviderResult(null, StatusCodes.Status409Conflict, "ServiceRemoved", "This connection cannot be used. Remove it and add it again.")
                : new UserModelProviderResult(providerConfiguration, StatusCodes.Status200OK, null, null, isChatOnly);
        }
    }
}
