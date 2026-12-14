using DiGi.Harness.Classes;
using DiGi.Harness.Interfaces;
using DiGi.Harness.WebAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// A tool that runs in the browser: the page declared it with the message (<see cref="IHarnessClientToolHost"/> accepted it), the model calls it, and the page answers.
    /// <para>A call registers itself on the session (<see cref="ChatSession.ClientToolCalls"/>), emits <see cref="ClientToolCallEvent"/> on the turn's event stream and waits for the page's answer to <c>sessions/{id}/toolresults</c>. Parallel calls of one step each wait for their own answer. With no answer within the timeout the model gets an error result and the call is removed; a closed session answers with an error; a cancelled turn removes the call and rethrows.</para>
    /// </summary>
    public class ClientTool : ITool, IHarnessWebAPIObject
    {
        private readonly Func<HarnessEvent, CancellationToken, Task>? func;
        private readonly long timestamp;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientTool"/> class for one turn.
        /// </summary>
        /// <param name="toolDefinition">The definition the page declared.</param>
        /// <param name="chatSession">The session whose page answers the calls.</param>
        /// <param name="func">The turn's event handler that streams <see cref="ClientToolCallEvent"/> to the page, or null.</param>
        /// <param name="timeout">How long a call waits for the page's answer.</param>
        /// <param name="timeProvider">The clock of the timeout and of the event's elapsed time; null for <see cref="TimeProvider.System"/>.</param>
        public ClientTool(ToolDefinition toolDefinition, ChatSession chatSession, Func<HarnessEvent, CancellationToken, Task>? func, TimeSpan timeout, TimeProvider? timeProvider = null)
        {
            ToolDefinition = toolDefinition;
            ChatSession = chatSession;
            this.func = func;
            Timeout = timeout;
            TimeProvider = timeProvider ?? TimeProvider.System;
            timestamp = TimeProvider.GetTimestamp();
        }

        /// <summary>
        /// Gets the definition sent to the model, as the page declared it.
        /// </summary>
        public ToolDefinition ToolDefinition { get; }

        /// <summary>
        /// Gets the session whose page answers the calls.
        /// </summary>
        public ChatSession ChatSession { get; }

        /// <summary>
        /// Gets how long a call waits for the page's answer.
        /// </summary>
        public TimeSpan Timeout { get; }

        /// <summary>
        /// Gets the clock of the timeout and of the event's elapsed time.
        /// </summary>
        public TimeProvider TimeProvider { get; }

        /// <summary>
        /// Asks the page to run the tool and waits for its answer.
        /// </summary>
        /// <param name="toolUseContent">The call made by the model, including its input.</param>
        /// <param name="cancellationToken">The token that cancels the turn.</param>
        /// <returns>The page's answer (its text and error flag); an error result when the call has no id, the id is already waiting, the page did not answer within <see cref="Timeout"/>, or the session was closed.</returns>
        public async Task<ToolResultContent> InvokeAsync(ToolUseContent toolUseContent, CancellationToken cancellationToken = default)
        {
            string? toolUseId = toolUseContent?.Id;
            if (toolUseContent is null || string.IsNullOrWhiteSpace(toolUseId))
            {
                return new ToolResultContent(toolUseId, "The call has no id, so the page cannot answer it.", true);
            }

            TaskCompletionSource<ToolResultContent> taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
            if (!ChatSession.ClientToolCalls.TryAdd(toolUseId, taskCompletionSource))
            {
                return new ToolResultContent(toolUseId, "A call with this id is already waiting for the page.", true);
            }

            try
            {
                if (func is not null)
                {
                    await func(new ClientToolCallEvent(toolUseId, toolUseContent.Name, toolUseContent.InputJson, TimeProvider.GetElapsedTime(timestamp).TotalMilliseconds), cancellationToken).ConfigureAwait(false);
                }

                ToolResultContent toolResultContent;
                try
                {
                    toolResultContent = await taskCompletionSource.Task.WaitAsync(Timeout, TimeProvider, cancellationToken).ConfigureAwait(false);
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

                return new ToolResultContent(toolUseId, toolResultContent.Text, toolResultContent.IsError);
            }
            finally
            {
                // An answered call stays registered, so a second answer is told apart (409) from an unknown id (404).
                if (!taskCompletionSource.Task.IsCompletedSuccessfully)
                {
                    taskCompletionSource.TrySetCanceled(CancellationToken.None);
                    ChatSession.ClientToolCalls.TryRemove(new KeyValuePair<string, TaskCompletionSource<ToolResultContent>>(toolUseId, taskCompletionSource));
                }
            }
        }
    }
}
