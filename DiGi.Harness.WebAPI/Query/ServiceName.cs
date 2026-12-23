using DiGi.Harness.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Harness.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Names the service behind an address, so the chat can say where the operator's own model runs: the listed service with the same host.
        /// </summary>
        /// <param name="userProviders">The services a user may connect.</param>
        /// <param name="baseUri">The address of the model.</param>
        /// <returns>The service as shown to the user, or null when no listed service has that host.</returns>
        public static string? ServiceName(this IEnumerable<UserProvider>? userProviders, string? baseUri)
        {
            if (!Uri.TryCreate(baseUri, UriKind.Absolute, out Uri? uri))
            {
                return null;
            }

            UserProvider? userProvider = userProviders?.FirstOrDefault(x => Uri.TryCreate(x?.BaseUri, UriKind.Absolute, out Uri? uri_Provider) && string.Equals(uri_Provider.Host, uri.Host, StringComparison.OrdinalIgnoreCase));
            return userProvider?.DisplayName ?? userProvider?.Name;
        }
    }
}
