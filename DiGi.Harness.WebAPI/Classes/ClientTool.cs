using DiGi.Harness.Classes;
using DiGi.Harness.Enums;
using DiGi.Harness.Interfaces;
using DiGi.Harness.WebAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// A tool that runs in the browser: the page declared its name with the message, the host supplied its definition (<see cref="IHarnessClientToolHost"/>), the model calls it, and the page answers.
    /// <para><b>Order.</b> The loop runs the calls of one step in parallel, but edits depend on order, so the client calls of a step go to the page one at a time in the model's order: a call finds its predecessor among the client calls of the last assistant message and waits until it has ended. After a failed client call the later ones of the step answer "Not run" without reaching the page: their input was planned on a state that no longer holds.</para>
    /// <para><b>One call.</b> It registers itself on the session (<see cref="ChatSession.ClientToolCalls"/>), then emits <see cref="ClientToolCallEvent"/> and starts its timeout. It ends in exactly one way: the page's answer (<c>sessions/{id}/toolresults</c>); an error result after <see cref="Timeout"/>; an error result when the session closes (<see cref="ChatSession.Closed"/>); or, when the turn is cancelled, the call is removed and the cancellation rethrown.</para>
    /// </summary>
    public class ClientTool : ITool, IHarnessWebAPIObject
    {
        private readonly Func<HarnessEvent, CancellationToken, Task>? func;
        private readonly HashSet<string> names;
        private readonly long timestamp;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientTool"/> class for one turn.
        /// </summary>
        /// <param name="toolDefinition">The host's definition of the tool.</param>
        /// <param name="chatSession">The session whose page answers the calls.</param>
        /// <param name="names">The names of every client tool of the turn, this one included: the calls ordered among each other.</param>
        /// <param name="func">The turn's event handler that streams <see cref="ClientToolCallEvent"/> to the page, or null.</param>
        /// <param name="timeout">How long a call waits for the page's answer once its event is sent.</param>
        /// <param name="timeProvider">The clock of the timeout and of the event's elapsed time; null for <see cref="TimeProvider.System"/>.</param>
        public ClientTool(ToolDefinition toolDefinition, ChatSession chatSession, IEnumerable<string> names, Func<HarnessEvent, CancellationToken, Task>? func, TimeSpan timeout, TimeProvider? timeProvider = null)
        {
            ToolDefinition = toolDefinition;
            ChatSession = chatSession;
            this.names = new HashSet<string>(names ?? [], StringComparer.Ordinal);
            this.func = func;
            Timeout = timeout;
            TimeProvider = timeProvider ?? TimeProvider.System;
            timestamp = TimeProvider.GetTimestamp();
        }

        /// <summary>
        /// Gets the definition sent to the model: the host's own.
        /// </summary>
        public ToolDefinition ToolDefinition { get; }

        /// <summary>
        /// Gets the session whose page answers the calls.
        /// </summary>
        public ChatSession ChatSession { get; }

        /// <summary>
        /// Gets how long a call waits for the page's answer once its event is sent.
        /// </summary>
        public TimeSpan Timeout { get; }

        /// <summary>
        /// Gets the clock of the timeout and of the event's elapsed time.
        /// </summary>
        public TimeProvider TimeProvider { get; }

        /// <summary>
        /// Asks the page to run the tool, after the previous client call of the step has ended, and waits for its answer.
        /// </summary>
        /// <param name="toolUseContent">The call made by the model, including its input.</param>
        /// <param name="cancellationToken">The token that cancels the turn.</param>
        /// <returns>The page's answer (its text and error flag); an error result when the call has no id or the id is already waiting, an earlier client call of the step failed, the page did not answer within <see cref="Timeout"/>, or the session closed.</returns>
        public async Task<ToolResultContent> InvokeAsync(ToolUseContent toolUseContent, CancellationToken cancellationToken = default)
        {
            string? toolUseId = toolUseContent?.Id;
            if (toolUseContent is null || string.IsNullOrWhiteSpace(toolUseId))
            {
                return new ToolResultContent(toolUseId, "The call has no id, so the page cannot answer it.", true);
            }

            // The client calls of the last assistant message, in the model's order: this call waits for the one before it.
            List<string> toolUseIds = [];
            Message? message = ChatSession.Conversation.Messages.LastOrDefault(x => x.Role == Role.Assistant);
            foreach (ToolUseContent toolUseContent_Step in message?.Contents?.OfType<ToolUseContent>() ?? [])
            {
                if (toolUseContent_Step.Id is string id && toolUseContent_Step.Name is string name && names.Contains(name))
                {
                    toolUseIds.Add(id);
                }
            }

            int index = toolUseIds.IndexOf(toolUseId);
            string? toolUseId_Previous = index > 0 ? toolUseIds[index - 1] : null;
            bool hasNext = index >= 0 && index < toolUseIds.Count - 1;

            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, ChatSession.Closed.Token);

            bool succeeded = false;
            TaskCompletionSource<ToolResultContent>? taskCompletionSource = null;
            try
            {
                if (toolUseId_Previous is not null)
                {
                    bool succeeded_Previous;
                    try
                    {
                        succeeded_Previous = await ChatSession.ClientToolCallOutcomes.GetOrAdd(toolUseId_Previous, x => new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously)).Task.WaitAsync(cancellationTokenSource.Token).ConfigureAwait(false);
                    }
                    finally
                    {
                        ChatSession.ClientToolCallOutcomes.TryRemove(toolUseId_Previous, out _);
                    }

                    if (!succeeded_Previous)
                    {
                        return new ToolResultContent(toolUseId, "Not run: an earlier call in this step failed.", true);
                    }
                }

                taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
                if (!ChatSession.ClientToolCalls.TryAdd(toolUseId, taskCompletionSource))
                {
                    taskCompletionSource = null;
                    return new ToolResultContent(toolUseId, "A call with this id is already waiting for the page.", true);
                }

                if (func is not null)
                {
                    await func(new ClientToolCallEvent(toolUseId, toolUseContent.Name, toolUseContent.InputJson, TimeProvider.GetElapsedTime(timestamp).TotalMilliseconds), cancellationToken).ConfigureAwait(false);
                }

                ToolResultContent toolResultContent;
                try
                {
                    toolResultContent = await taskCompletionSource.Task.WaitAsync(Timeout, TimeProvider, cancellationTokenSource.Token).ConfigureAwait(false);
                }
                catch (TimeoutException) when (taskCompletionSource.TrySetCanceled(CancellationToken.None))
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: client tool {ToolName} got no answer from the page within {Seconds} s (SessionId={SessionId}).", toolUseContent.Name ?? string.Empty, Math.Round(Timeout.TotalSeconds), ChatSession.Id);
                    return new ToolResultContent(toolUseId, string.Concat("The page did not answer within ", Math.Round(Timeout.TotalSeconds).ToString(CultureInfo.InvariantCulture), " s."), true);
                }
                catch (TimeoutException)
                {
                    // The answer arrived together with the timeout and won.
                    toolResultContent = await taskCompletionSource.Task.ConfigureAwait(false);
                }

                succeeded = !toolResultContent.IsError;
                return new ToolResultContent(toolUseId, toolResultContent.Text, toolResultContent.IsError);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException) when (ChatSession.Closed.IsCancellationRequested)
            {
                return new ToolResultContent(toolUseId, "The chat session was closed before the page answered.", true);
            }
            finally
            {
                // An answered call stays registered, so a second answer is told apart (409) from an unknown id (404).
                if (taskCompletionSource is not null && !taskCompletionSource.Task.IsCompletedSuccessfully)
                {
                    taskCompletionSource.TrySetCanceled(CancellationToken.None);
                    ChatSession.ClientToolCalls.TryRemove(new KeyValuePair<string, TaskCompletionSource<ToolResultContent>>(toolUseId, taskCompletionSource));
                }

                if (hasNext)
                {
                    ChatSession.ClientToolCallOutcomes.GetOrAdd(toolUseId, x => new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously)).TrySetResult(succeeded);
                }
            }
        }
    }
}
