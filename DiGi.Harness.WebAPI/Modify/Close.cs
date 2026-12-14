using DiGi.Harness.WebAPI.Classes;
using System;

namespace DiGi.Harness.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Marks a session as closed by cancelling <see cref="ChatSession.Closed"/>: a client tool call still waiting for the page ends with an error result instead of waiting for a page that can no longer reach the session.
        /// <para>Called whenever a session leaves the store: deleted by its owner, evicted by a newer session of the same user (even mid-turn) or removed after its idle timeout.</para>
        /// </summary>
        /// <param name="chatSession">The session.</param>
        /// <returns>True when the session was open until this call.</returns>
        public static bool Close(this ChatSession? chatSession)
        {
            if (chatSession is null || chatSession.Closed.IsCancellationRequested)
            {
                return false;
            }

            try
            {
                chatSession.Closed.Cancel();
            }
            catch (AggregateException aggregateException)
            {
                Serilog.Modify.Log(aggregateException, "Harness: closing session {SessionId} failed in a callback.", chatSession.Id);
            }

            return true;
        }
    }
}
