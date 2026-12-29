using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// One chat session: its owner, its conversation (locked to one provider) and the gate that lets one turn run at a time.
    /// </summary>
    public class ChatSession : IHarnessWebAPIObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChatSession"/> class.
        /// </summary>
        /// <param name="id">The session id.</param>
        /// <param name="ownerId">The id of the user who owns the session.</param>
        /// <param name="conversation">The conversation, locked to one provider.</param>
        /// <param name="createdAt">The creation time.</param>
        public ChatSession(string id, string ownerId, Conversation conversation, DateTimeOffset createdAt)
        {
            Id = id;
            OwnerId = ownerId;
            Conversation = conversation;
            CreatedAt = createdAt;
            LastActivity = createdAt;
        }

        /// <summary>
        /// Gets the session id.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Gets the id of the user who owns the session.
        /// </summary>
        public string OwnerId { get; }

        /// <summary>
        /// Gets the conversation, locked to one provider.
        /// </summary>
        public Conversation Conversation { get; }

        /// <summary>
        /// Gets the creation time.
        /// </summary>
        public DateTimeOffset CreatedAt { get; }

        /// <summary>
        /// Gets or sets the time of the last request on the session; the idle timeout counts from it.
        /// </summary>
        public DateTimeOffset LastActivity { get; set; }

        /// <summary>
        /// Gets the gate that lets one turn run at a time; a second request while a turn runs answers 409.
        /// </summary>
        public SemaphoreSlim SemaphoreSlim { get; } = new(1, 1);

        /// <summary>
        /// Gets the client tool calls of the session keyed by tool-use id: one entry per call a page was asked to run (<see cref="ClientTool"/>), completed by the page's answer (<see cref="Modify.Answer(ChatSession?, ToolResultContent?)"/>).
        /// <para>An entry is added just before its <see cref="ClientToolCallEvent"/> is sent. An answered call stays, so a second answer is told apart from an unknown id; a call that timed out, ended with the session or whose turn was cancelled is removed.</para>
        /// </summary>
        public ConcurrentDictionary<string, TaskCompletionSource<ToolResultContent>> ClientToolCalls { get; } = new(StringComparer.Ordinal);

        /// <summary>
        /// Gets how the client tool calls of a step ended, keyed by tool-use id, so the next client call of the same step can wait for its predecessor (<see cref="ClientTool"/>): true when it succeeded.
        /// <para>An entry is added by whichever of the two calls comes first and removed by the successor.</para>
        /// </summary>
        public ConcurrentDictionary<string, TaskCompletionSource<bool>> ClientToolCallOutcomes { get; } = new(StringComparer.Ordinal);

        /// <summary>
        /// Gets the token source cancelled when the session leaves the store (<see cref="Modify.Close(ChatSession?)"/>): deleted, evicted or expired. Work that outlives a request, such as a client tool call waiting for the page, ends on it.
        /// </summary>
        public CancellationTokenSource Closed { get; } = new();
    }
}
