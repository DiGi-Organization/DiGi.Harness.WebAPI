namespace DiGi.Harness.WebAPI.Enums
{
    /// <summary>
    /// The outcome of a page's answer to a client tool call (<see cref="Modify.Answer(Classes.ChatSession?, Harness.Classes.ToolResultContent?)"/>).
    /// </summary>
    public enum ClientToolAnswer
    {
        /// <summary>
        /// No outcome: the session or the answer is missing.
        /// </summary>
        Undefined,

        /// <summary>
        /// The answer was handed to the waiting call.
        /// </summary>
        Accepted,

        /// <summary>
        /// No call of that id is waiting: it is unknown, it timed out, or its turn was cancelled.
        /// </summary>
        Unknown,

        /// <summary>
        /// The call has already been answered.
        /// </summary>
        Answered,
    }
}
