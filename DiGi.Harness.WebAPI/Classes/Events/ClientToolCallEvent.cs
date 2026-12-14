using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// The model called a client tool: the page runs it and posts the result to <c>sessions/{id}/toolresults</c> with the same <see cref="ToolUseId"/>.
    /// <para>Emitted by <see cref="ClientTool"/> after the <see cref="ToolCallStartedEvent"/> of the same call and before its <see cref="ToolCallCompletedEvent"/>. The serialized type name (<c>_type</c>) is a wire contract of <c>harness-chat-core.js</c>.</para>
    /// </summary>
    public class ClientToolCallEvent : HarnessEvent, IHarnessWebAPISerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(ToolUseId))]
        private readonly string? toolUseId;

        [JsonInclude, JsonPropertyName(nameof(ToolName))]
        private readonly string? toolName;

        [JsonInclude, JsonPropertyName(nameof(InputJson))]
        private readonly string? inputJson;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientToolCallEvent"/> class.
        /// </summary>
        /// <param name="toolUseId">The call identifier, echoed by the page's answer.</param>
        /// <param name="toolName">The name of the client tool.</param>
        /// <param name="inputJson">The input as JSON text.</param>
        /// <param name="elapsedMilliseconds">The time elapsed since the turn started, in milliseconds.</param>
        public ClientToolCallEvent(string? toolUseId, string? toolName, string? inputJson, double elapsedMilliseconds)
            : base(elapsedMilliseconds)
        {
            this.toolUseId = toolUseId;
            this.toolName = toolName;
            this.inputJson = inputJson;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientToolCallEvent"/> class by copying another instance.
        /// </summary>
        /// <param name="clientToolCallEvent">The instance to copy from.</param>
        public ClientToolCallEvent(ClientToolCallEvent? clientToolCallEvent)
            : base(clientToolCallEvent)
        {
            if (clientToolCallEvent is not null)
            {
                toolUseId = clientToolCallEvent.toolUseId;
                toolName = clientToolCallEvent.toolName;
                inputJson = clientToolCallEvent.inputJson;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientToolCallEvent"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read from.</param>
        public ClientToolCallEvent(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the call identifier, echoed by the page's answer.
        /// </summary>
        [JsonIgnore]
        public string? ToolUseId => toolUseId;

        /// <summary>
        /// Gets the name of the client tool.
        /// </summary>
        [JsonIgnore]
        public string? ToolName => toolName;

        /// <summary>
        /// Gets the input as JSON text.
        /// </summary>
        [JsonIgnore]
        public string? InputJson => inputJson;
    }
}
