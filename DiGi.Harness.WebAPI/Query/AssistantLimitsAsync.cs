using DiGi.Harness.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the account's limits of the assistant and today's use. The user service has already applied the user's own lower value.
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="userWebAPIUri">The base address of the user service.</param>
        /// <param name="token">The user's session token.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The limits, or null when any of the four limits or either count is missing: an unreadable value refuses, it never defaults.</returns>
        public static async Task<AssistantLimits?> AssistantLimitsAsync(this HttpClient? httpClient, Uri? userWebAPIUri, string? token, CancellationToken cancellationToken = default)
        {
            UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, token, HttpMethod.Get, "user/assistant/settings", null, cancellationToken).ConfigureAwait(false);
            if (userWebAPIResult.JsonNode is not JsonObject jsonObject || jsonObject["Settings"] is not JsonArray jsonArray_Settings || jsonObject["Usage"] is not JsonArray jsonArray_Usage)
            {
                return null;
            }

            Dictionary<string, long> values = [];
            foreach (JsonNode? jsonNode in jsonArray_Settings)
            {
                if ((jsonNode as JsonObject)?["Key"] is JsonValue jsonValue_Key && jsonValue_Key.TryGetValue(out string? key) && key is not null && jsonNode["Value"] is JsonValue jsonValue && jsonValue.TryGetValue(out long value))
                {
                    values[key] = value;
                }
            }

            AssistantUsageCount? assistantUsageCount = null;
            AssistantUsageCount? assistantUsageCount_Own = null;
            foreach (JsonNode? jsonNode in jsonArray_Usage)
            {
                if ((jsonNode as JsonObject)?["OwnModel"] is JsonValue jsonValue_Own && jsonValue_Own.TryGetValue(out bool ownModel) && jsonNode["Messages"] is JsonValue jsonValue_Messages && jsonValue_Messages.TryGetValue(out long messages) && jsonNode["Tokens"] is JsonValue jsonValue_Tokens && jsonValue_Tokens.TryGetValue(out long tokens))
                {
                    if (ownModel)
                    {
                        assistantUsageCount_Own = new AssistantUsageCount(messages, tokens);
                    }
                    else
                    {
                        assistantUsageCount = new AssistantUsageCount(messages, tokens);
                    }
                }
            }

            if (assistantUsageCount is null || assistantUsageCount_Own is null
                || !values.TryGetValue(Constants.AssistantSettingKey.MessagesPerHour, out long messagesPerHour)
                || !values.TryGetValue(Constants.AssistantSettingKey.MessagesPerDay, out long messagesPerDay)
                || !values.TryGetValue(Constants.AssistantSettingKey.TokensPerDay, out long tokensPerDay)
                || !values.TryGetValue(Constants.AssistantSettingKey.OwnMessagesPerDay, out long ownMessagesPerDay))
            {
                return null;
            }

            return new AssistantLimits(messagesPerHour, messagesPerDay, tokensPerDay, ownMessagesPerDay, assistantUsageCount, assistantUsageCount_Own);
        }
    }
}
