namespace DiGi.Harness.WebAPI.Constants
{
    /// <summary>
    /// The keys of the assistant's limits in the settings of the user service.
    /// </summary>
    public static class AssistantSettingKey
    {
        /// <summary>
        /// Messages per hour, whichever model answers.
        /// </summary>
        public const string MessagesPerHour = "assistant.messagesPerHour";

        /// <summary>
        /// Messages per day with the operator's models.
        /// </summary>
        public const string MessagesPerDay = "assistant.messagesPerDay";

        /// <summary>
        /// Tokens per day with the operator's models.
        /// </summary>
        public const string TokensPerDay = "assistant.tokensPerDay";

        /// <summary>
        /// Messages per day with the user's own models.
        /// </summary>
        public const string OwnMessagesPerDay = "assistant.ownMessagesPerDay";
    }
}
