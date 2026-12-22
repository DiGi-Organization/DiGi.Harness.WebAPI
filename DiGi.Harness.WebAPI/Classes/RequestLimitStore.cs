using DiGi.Harness.WebAPI.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// When each account last used a limited route. Kept in memory, per site: a restart forgets it, and two sites count apart.
    /// </summary>
    public class RequestLimitStore : IHarnessWebAPIObject
    {
        /// <summary>
        /// Gets the moments of the requests still counted, by the name of the limit and the account.
        /// </summary>
        public ConcurrentDictionary<string, Queue<DateTimeOffset>> Requests { get; } = new(StringComparer.OrdinalIgnoreCase);
    }
}
