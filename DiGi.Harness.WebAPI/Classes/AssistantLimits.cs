using DiGi.Harness.WebAPI.Interfaces;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// An account's limits of the assistant as they hold now, and what of them is used today. A day is a day in UTC.
    /// </summary>
    public class AssistantLimits : IHarnessWebAPIObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantLimits"/> class.
        /// </summary>
        /// <param name="messagesPerHour">Messages per hour, whichever model answers.</param>
        /// <param name="messagesPerDay">Messages per day with the operator's models.</param>
        /// <param name="tokensPerDay">Tokens per day with the operator's models.</param>
        /// <param name="ownMessagesPerDay">Messages per day with own models.</param>
        /// <param name="assistantUsageCount">What the operator's models have used today.</param>
        /// <param name="assistantUsageCount_Own">What own models have used today.</param>
        public AssistantLimits(long messagesPerHour, long messagesPerDay, long tokensPerDay, long ownMessagesPerDay, AssistantUsageCount assistantUsageCount, AssistantUsageCount assistantUsageCount_Own)
        {
            MessagesPerHour = messagesPerHour;
            MessagesPerDay = messagesPerDay;
            TokensPerDay = tokensPerDay;
            OwnMessagesPerDay = ownMessagesPerDay;
            AssistantUsageCount = assistantUsageCount;
            AssistantUsageCount_Own = assistantUsageCount_Own;
        }

        /// <summary>
        /// Gets the messages per hour, whichever model answers.
        /// </summary>
        public long MessagesPerHour { get; }

        /// <summary>
        /// Gets the messages per day with the operator's models.
        /// </summary>
        public long MessagesPerDay { get; }

        /// <summary>
        /// Gets the tokens per day with the operator's models.
        /// </summary>
        public long TokensPerDay { get; }

        /// <summary>
        /// Gets the messages per day with own models.
        /// </summary>
        public long OwnMessagesPerDay { get; }

        /// <summary>
        /// Gets what the operator's models have used today.
        /// </summary>
        public AssistantUsageCount AssistantUsageCount { get; }

        /// <summary>
        /// Gets what own models have used today.
        /// </summary>
        public AssistantUsageCount AssistantUsageCount_Own { get; }
    }
}
