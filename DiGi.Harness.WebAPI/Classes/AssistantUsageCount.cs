using DiGi.Harness.WebAPI.Interfaces;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// Today's messages and tokens of one account with one kind of model.
    /// </summary>
    public class AssistantUsageCount : IHarnessWebAPIObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantUsageCount"/> class.
        /// </summary>
        /// <param name="messages">The messages counted today.</param>
        /// <param name="tokens">The tokens counted today.</param>
        public AssistantUsageCount(long messages, long tokens)
        {
            Messages = messages;
            Tokens = tokens;
        }

        /// <summary>
        /// Gets the messages counted today.
        /// </summary>
        public long Messages { get; }

        /// <summary>
        /// Gets the tokens counted today.
        /// </summary>
        public long Tokens { get; }
    }
}
