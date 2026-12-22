using DiGi.Harness.WebAPI.Classes;
using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Adds to today's count of the account's use of the assistant.
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="userWebAPIUri">The base address of the user service.</param>
        /// <param name="token">The user's session token.</param>
        /// <param name="ownModel">Whether the use is of an own model.</param>
        /// <param name="messages">The messages to add.</param>
        /// <param name="tokens">The tokens to add.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>Today's totals after the addition, or null when it could not be counted.</returns>
        public static async Task<AssistantUsageCount?> AddAssistantUsageAsync(this HttpClient? httpClient, Uri? userWebAPIUri, string? token, bool ownModel, long messages, long tokens, CancellationToken cancellationToken = default)
        {
            JsonObject jsonObject_Body = new()
            {
                ["OwnModel"] = ownModel,
                ["Messages"] = messages,
                ["Tokens"] = tokens,
            };

            UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, token, HttpMethod.Post, "user/assistant/usage", jsonObject_Body, cancellationToken).ConfigureAwait(false);
            if (userWebAPIResult.JsonNode is not JsonObject jsonObject
                || jsonObject["Messages"] is not JsonValue jsonValue_Messages || !jsonValue_Messages.TryGetValue(out long messages_Total)
                || jsonObject["Tokens"] is not JsonValue jsonValue_Tokens || !jsonValue_Tokens.TryGetValue(out long tokens_Total))
            {
                return null;
            }

            return new AssistantUsageCount(messages_Total, tokens_Total);
        }
    }
}
