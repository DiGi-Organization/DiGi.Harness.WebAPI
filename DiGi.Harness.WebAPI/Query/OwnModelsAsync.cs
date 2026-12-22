using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the connections of a user that the chat can offer: models at a cloud service on the list. A model on a computer, a service no longer offered and a model name with control characters or over <see cref="Harness.Constants.Default.MaxModelNameCharacters"/> characters are left out.
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="userWebAPIUri">The base address of the user service.</param>
        /// <param name="token">The user's session token.</param>
        /// <param name="userProviders">The services a user may connect.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The connections, or null when the list could not be read.</returns>
        public static async Task<List<OwnModel>?> OwnModelsAsync(this HttpClient? httpClient, Uri? userWebAPIUri, string? token, IEnumerable<UserProvider>? userProviders, CancellationToken cancellationToken = default)
        {
            UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, token, HttpMethod.Get, "user/models", null, cancellationToken).ConfigureAwait(false);
            if (userWebAPIResult.JsonNode is not JsonArray jsonArray)
            {
                return null;
            }

            List<OwnModel> result = [];
            foreach (JsonObject jsonObject in jsonArray.OfType<JsonObject>())
            {
                // UserModelKind.Cloud
                if (!Guid.TryParse((jsonObject["Id"] as JsonValue)?.ToString(), out Guid id) || (jsonObject["Kind"] as JsonValue)?.TryGetValue(out int kind) != true || kind != 1)
                {
                    continue;
                }

                string? service = (jsonObject["Provider"] as JsonValue)?.ToString();
                UserProvider? userProvider = userProviders?.FirstOrDefault(x => string.Equals(x?.Name, service, StringComparison.Ordinal));
                string? model = (jsonObject["Model"] as JsonValue)?.ToString();
                if (userProvider is null || string.IsNullOrWhiteSpace(model) || model.Length > Harness.Constants.Default.MaxModelNameCharacters || model.Any(char.IsControl))
                {
                    continue;
                }

                string name = (jsonObject["Name"] as JsonValue)?.ToString() ?? model;
                bool isDefault = (jsonObject["IsDefault"] as JsonValue)?.TryGetValue(out bool isDefault_Temp) == true && isDefault_Temp;

                // UserModelTestResult.ChatOnly
                bool isChatOnly = (jsonObject["TestResult"] as JsonValue)?.TryGetValue(out int testResult) == true && testResult == 2;

                result.Add(new OwnModel(id, name, model, userProvider, isDefault, isChatOnly));
            }

            return result;
        }
    }
}
