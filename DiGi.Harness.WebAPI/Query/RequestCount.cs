using DiGi.Harness.WebAPI.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Harness.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Counts the requests of the last hour that <see cref="Modify.TryAddRequest"/> holds against a limit, without counting a new one.
        /// </summary>
        /// <param name="requestLimitStore">The counts. This value can be null.</param>
        /// <param name="key">The limit and the account. This value can be null.</param>
        /// <param name="now">The moment the hour ends at.</param>
        /// <returns>The number of requests in the hour before <paramref name="now"/>; zero when nothing was counted.</returns>
        public static int RequestCount(this RequestLimitStore? requestLimitStore, string? key, DateTimeOffset now)
        {
            if (requestLimitStore is null || string.IsNullOrWhiteSpace(key) || !requestLimitStore.Requests.TryGetValue(key, out Queue<DateTimeOffset>? dateTimeOffsets))
            {
                return 0;
            }

            TimeSpan timeSpan = TimeSpan.FromHours(1);
            int result = 0;
            lock (dateTimeOffsets)
            {
                foreach (DateTimeOffset dateTimeOffset in dateTimeOffsets)
                {
                    if (now - dateTimeOffset < timeSpan)
                    {
                        result++;
                    }
                }
            }

            return result;
        }
    }
}
