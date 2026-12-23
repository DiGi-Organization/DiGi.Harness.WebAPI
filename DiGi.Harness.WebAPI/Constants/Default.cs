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

        /// <summary>
        /// The most model listings, and the most model tests, one account may ask for in an hour, each counted on its own.
        /// </summary>
        public const int MaxUserModelRequestsPerHour = 10;

        /// <summary>
        /// The maximum size of a request body about a user's model, in bytes.
        /// </summary>
        public const int MaxUserModelRequestBytes = 16 * 1024;

        /// <summary>
        /// The longest key of a service that is accepted.
        /// </summary>
        public const int MaxKeyCharacters = 4096;

        /// <summary>
        /// How long the test of a model may take, in seconds.
        /// </summary>
        public const int ModelTestTimeoutSeconds = 120;

        /// <summary>
        /// How long one request to the user service may take, in seconds.
        /// </summary>
        public const int UserWebAPITimeoutSeconds = 30;

        /// <summary>
        /// How far the clock of the user service may be ahead of this server's when the age of a sign-in is checked, in seconds.
        /// </summary>
        public const int ClockDifferenceSeconds = 120;

        /// <summary>
        /// The maximum number of bytes read of an answer of the user service: 1 Mi.
        /// </summary>
        public const int MaxUserWebAPIResponseBytes = 1024 * 1024;

        /// <summary>
        /// What the name of a provider made of a user's own connection starts with; the connection's identifier follows.
        /// </summary>
        public const string OwnModelPrefix = "own:";

        /// <summary>
        /// The header that says a request comes from the assistant. A request carrying it may not use a user's own models.
        /// </summary>
        public const string SubjectHeaderName = "X-DiGi-Subject";

        /// <summary>
        /// The most characters of a connection's name the chat shows.
        /// </summary>
        public const int MaxOwnModelNameCharacters = 60;

        /// <summary>
        /// The last characters of a key that are kept readable beside the sealed key, as the settings card does.
        /// </summary>
        public const int KeyHintCharacters = 4;
    }
}
