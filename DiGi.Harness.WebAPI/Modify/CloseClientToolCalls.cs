using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Classes;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Answers every waiting client tool call of a session with an error result, so a turn does not wait for a page that can no longer reach the session.
        /// <para>Called when the session is removed (deleted by its owner or evicted by a newer session); calls already answered keep their result.</para>
        /// </summary>
        /// <param name="chatSession">The session.</param>
        /// <returns>The number of calls answered with the error.</returns>
        public static int CloseClientToolCalls(this ChatSession? chatSession)
        {
            if (chatSession is null)
            {
                return 0;
            }

            int result = 0;
            foreach (KeyValuePair<string, TaskCompletionSource<ToolResultContent>> keyValuePair in chatSession.ClientToolCalls)
            {
                if (keyValuePair.Value.TrySetResult(new ToolResultContent(keyValuePair.Key, "The chat session was closed before the page answered.", true)))
                {
                    result++;
                }
            }

            return result;
        }
    }
}
