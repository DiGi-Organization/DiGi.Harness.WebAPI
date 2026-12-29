using DiGi.Harness.WebAPI.Classes;
using DiGi.Harness.WebAPI.Enums;
using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Asks the user service what the operator lets the account do with the assistant.
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="userWebAPIUri">The base address of the user service.</param>
        /// <param name="token">The user's session token.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The setting, <see cref="AssistantAccess.Undefined"/> for a number that is not known, or null when it could not be read. Everything but the two values that open a model refuses the chat.</returns>
        public static async Task<AssistantAccess?> AssistantAccessAsync(this HttpClient? httpClient, Uri? userWebAPIUri, string? token, CancellationToken cancellationToken = default)
        {
            UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, token, HttpMethod.Get, "user/assistantaccess", null, cancellationToken).ConfigureAwait(false);
            if ((userWebAPIResult.JsonNode as JsonObject)?["AssistantAccess"] is not JsonValue jsonValue || !jsonValue.TryGetValue(out int value))
            {
                return null;
            }

            AssistantAccess assistantAccess = (AssistantAccess)value;
            return Enum.IsDefined(assistantAccess) ? assistantAccess : AssistantAccess.Undefined;
        }
    }
}
