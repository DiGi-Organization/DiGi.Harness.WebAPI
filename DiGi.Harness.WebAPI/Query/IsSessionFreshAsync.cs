using DiGi.Harness.WebAPI.Classes;
using System;
using System.Globalization;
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
        /// Asks the user service when the user last entered their password, and says whether that is recent enough for a change that could spend their money.
        /// </summary>
        /// <param name="httpClient">The client.</param>
        /// <param name="userWebAPIUri">The base address of the user service.</param>
        /// <param name="token">The user's session token.</param>
        /// <param name="now">The moment to compare with.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>True when the password was entered within <see cref="DiGi.WebAPI.Constants.Session.FreshMinutes"/> (a moment up to <see cref="Constants.Default.ClockDifferenceSeconds"/> ahead counts as now), false when it was not, and null when the session could not be read.</returns>
        public static async Task<bool?> IsSessionFreshAsync(this HttpClient? httpClient, Uri? userWebAPIUri, string? token, DateTimeOffset now, CancellationToken cancellationToken = default)
        {
            UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, token, HttpMethod.Get, "user/session", null, cancellationToken).ConfigureAwait(false);
            if (userWebAPIResult.JsonNode is not JsonObject jsonObject)
            {
                return null;
            }

            // The name's casing is the service's serializer's choice.
            JsonNode? jsonNode = jsonObject.FirstOrDefault(x => string.Equals(x.Key, "AuthTime", StringComparison.OrdinalIgnoreCase)).Value;
            if (jsonNode is not JsonValue jsonValue || !jsonValue.TryGetValue(out string? text) || !DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTimeOffset dateTimeOffset))
            {
                return false;
            }

            // The sign-in was stamped by another server, whose clock may be ahead, so a sign-in of just now can seem to lie in the future.
            TimeSpan timeSpan = now - dateTimeOffset;
            return timeSpan >= -TimeSpan.FromSeconds(Constants.Default.ClockDifferenceSeconds) && timeSpan <= TimeSpan.FromMinutes(DiGi.WebAPI.Constants.Session.FreshMinutes);
        }
    }
}
