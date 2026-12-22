using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Interfaces;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// A user's connection opened for one use, or why it could not be.
    /// <para>The provider holds the user's key: keep it for that use only, and never log or serialize it.</para>
    /// </summary>
    public class UserModelProviderResult : IHarnessWebAPIObject, Core.Interfaces.IResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserModelProviderResult"/> class.
        /// </summary>
        /// <param name="providerConfiguration">The provider, or null when the connection cannot be used.</param>
        /// <param name="statusCode">The HTTP status to answer with: 200, 401, 404, 409 or 503.</param>
        /// <param name="reason">A word for why the connection cannot be used, or null.</param>
        /// <param name="message">The same for a person, or null.</param>
        /// <param name="isChatOnly">Whether the connection cannot use tools.</param>
        public UserModelProviderResult(ProviderConfiguration? providerConfiguration, int statusCode, string? reason, string? message, bool isChatOnly = false)
        {
            ProviderConfiguration = providerConfiguration;
            StatusCode = statusCode;
            Reason = reason;
            Message = message;
            IsChatOnly = isChatOnly;
        }

        /// <summary>
        /// Gets the provider, or null when the connection cannot be used.
        /// </summary>
        public ProviderConfiguration? ProviderConfiguration { get; }

        /// <summary>
        /// Gets the HTTP status to answer with.
        /// </summary>
        public int StatusCode { get; }

        /// <summary>
        /// Gets a word for why the connection cannot be used.
        /// </summary>
        public string? Reason { get; }

        /// <summary>
        /// Gets why the connection cannot be used, for a person.
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// Gets a value indicating whether the connection's test showed that it cannot use tools.
        /// </summary>
        public bool IsChatOnly { get; }
    }
}
