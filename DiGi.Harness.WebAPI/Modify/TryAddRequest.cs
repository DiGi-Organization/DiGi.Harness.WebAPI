using DiGi.Harness.WebAPI.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Harness.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Counts one request against a limit of so many in any hour.
        /// </summary>
        /// <param name="requestLimitStore">The counts.</param>
        /// <param name="key">The limit and the account.</param>
        /// <param name="limit">The most requests in an hour.</param>
        /// <param name="now">The moment of the request.</param>
        /// <param name="retryAfter">When the request is refused, how long until the next one is taken; otherwise zero.</param>
        /// <returns>True when the request is within the limit and is now counted; a refused request is not counted.</returns>
        public static bool TryAddRequest(this RequestLimitStore? requestLimitStore, string? key, int limit, DateTimeOffset now, out TimeSpan retryAfter)
        {
            retryAfter = TimeSpan.Zero;
            if (requestLimitStore is null || string.IsNullOrWhiteSpace(key) || limit <= 0)
            {
                return false;
            }

            TimeSpan timeSpan = TimeSpan.FromHours(1);
            Queue<DateTimeOffset> dateTimeOffsets = requestLimitStore.Requests.GetOrAdd(key, x => new Queue<DateTimeOffset>());
            lock (dateTimeOffsets)
            {
                while (dateTimeOffsets.Count != 0 && now - dateTimeOffsets.Peek() >= timeSpan)
                {
                    dateTimeOffsets.Dequeue();
                }

                if (dateTimeOffsets.Count >= limit)
                {
                    retryAfter = dateTimeOffsets.Peek() + timeSpan - now;
                    return false;
                }

                dateTimeOffsets.Enqueue(now);
                return true;
            }
        }
    }
}
