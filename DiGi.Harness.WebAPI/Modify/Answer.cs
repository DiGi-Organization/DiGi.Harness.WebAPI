using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Classes;
using DiGi.Harness.WebAPI.Enums;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Hands a page's answer to the client tool call waiting for it (<see cref="ChatSession.ClientToolCalls"/>, keyed by <see cref="ToolResultContent.ToolUseId"/>).
        /// </summary>
        /// <param name="chatSession">The session owning the call.</param>
        /// <param name="toolResultContent">The answer: the tool-use id, the result text and whether the tool failed.</param>
        /// <returns><see cref="ClientToolAnswer.Accepted"/> when handed over; <see cref="ClientToolAnswer.Answered"/> when the call already has a result; <see cref="ClientToolAnswer.Unknown"/> when no call of that id is waiting (never made, timed out or cancelled); <see cref="ClientToolAnswer.Undefined"/> when the session, the answer or its id is missing.</returns>
        public static ClientToolAnswer Answer(this ChatSession? chatSession, ToolResultContent? toolResultContent)
        {
            if (chatSession is null || toolResultContent is null || string.IsNullOrWhiteSpace(toolResultContent.ToolUseId))
            {
                return ClientToolAnswer.Undefined;
            }

            if (!chatSession.ClientToolCalls.TryGetValue(toolResultContent.ToolUseId, out TaskCompletionSource<ToolResultContent>? taskCompletionSource) || taskCompletionSource.Task.IsCanceled)
            {
                return ClientToolAnswer.Unknown;
            }

            if (taskCompletionSource.TrySetResult(toolResultContent))
            {
                return ClientToolAnswer.Accepted;
            }

            // The call can time out between the lookup and the answer.
            return taskCompletionSource.Task.IsCanceled ? ClientToolAnswer.Unknown : ClientToolAnswer.Answered;
        }
    }
}
