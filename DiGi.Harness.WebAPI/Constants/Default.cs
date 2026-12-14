namespace DiGi.Harness.WebAPI.Constants
{
    /// <summary>
    /// Defaults of the harness web layer.
    /// </summary>
    public static class Default
    {
        /// <summary>
        /// The name of the <see cref="System.Net.Http.IHttpClientFactory"/> client used for model requests.
        /// </summary>
        public const string HttpClientName = "DiGi.Harness";

        /// <summary>
        /// How long a chat session lives without a request, in minutes.
        /// </summary>
        public const int SessionIdleTimeoutMinutes = 120;

        /// <summary>
        /// How many chat sessions one user may hold.
        /// </summary>
        public const int MaxSessionsPerUser = 5;

        /// <summary>
        /// The maximum length of one user message, in characters.
        /// </summary>
        public const int MaxMessageCharacters = 8000;

        /// <summary>
        /// The maximum length of a thinking summary line, in characters.
        /// </summary>
        public const int MaxThinkingSummaryCharacters = 200;

        /// <summary>
        /// How often a comment line keeps an idle event stream open through proxies, in seconds.
        /// </summary>
        public const int KeepAliveSeconds = 15;

        /// <summary>
        /// How long a client tool call waits for the page's answer, in seconds.
        /// </summary>
        public const int ClientToolTimeoutSeconds = 120;

        /// <summary>
        /// The maximum number of client tools a page may declare with one message.
        /// </summary>
        public const int MaxClientTools = 64;

        /// <summary>
        /// The maximum length of a client tool name, in characters (the model providers' limit).
        /// </summary>
        public const int MaxClientToolNameCharacters = 64;

        /// <summary>
        /// The maximum size of a page's answer to a client tool call (<c>toolresults</c>), in bytes: a few times the default result cap of 20 000 characters; a larger body answers 413.
        /// </summary>
        public const int MaxToolResultRequestBytes = 256 * 1024;
    }
}
