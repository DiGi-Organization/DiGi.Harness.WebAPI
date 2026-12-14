using DiGi.Harness.Classes;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace DiGi.Harness.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the client tools a page declared with a message (<c>ClientTools</c>): an array of <c>{"name", "description", "input_schema"}</c> objects, the Anthropic tool format.
        /// <para>A name is 1 to <see cref="Constants.Default.MaxClientToolNameCharacters"/> letters, digits, <c>_</c> or <c>-</c>, unique within the array; <c>description</c> is a string (empty allowed); <c>input_schema</c> is a JSON object whose <c>type</c> is <c>object</c>. At most <see cref="Constants.Default.MaxClientTools"/> tools.</para>
        /// </summary>
        /// <param name="jsonNode">The <c>ClientTools</c> value of the request body.</param>
        /// <returns>The definitions; empty when <paramref name="jsonNode"/> is null; null when it is not a valid declaration (the message answers 400).</returns>
        public static List<ToolDefinition>? ClientToolDefinitions(this JsonNode? jsonNode)
        {
            if (jsonNode is null)
            {
                return [];
            }

            if (jsonNode is not JsonArray jsonArray || jsonArray.Count > Constants.Default.MaxClientTools)
            {
                return null;
            }

            HashSet<string> names = [];
            List<ToolDefinition> result = [];
            foreach (JsonNode? jsonNode_Tool in jsonArray)
            {
                if (jsonNode_Tool is not JsonObject jsonObject_Tool)
                {
                    return null;
                }

                string? name = (jsonObject_Tool["name"] as JsonValue)?.TryGetValue(out string? name_Temp) == true ? name_Temp : null;
                if (name is null || name.Length == 0 || name.Length > Constants.Default.MaxClientToolNameCharacters || !names.Add(name))
                {
                    return null;
                }

                foreach (char @char in name)
                {
                    if (!(@char is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9') or '_' or '-'))
                    {
                        return null;
                    }
                }

                string? description = null;
                if (jsonObject_Tool["description"] is JsonNode jsonNode_Description && !((jsonNode_Description as JsonValue)?.TryGetValue(out description) == true))
                {
                    return null;
                }

                if (jsonObject_Tool["input_schema"] is not JsonObject jsonObject_InputSchema || (jsonObject_InputSchema["type"] as JsonValue)?.TryGetValue(out string? type) != true || type != "object")
                {
                    return null;
                }

                result.Add(new ToolDefinition(name, description ?? string.Empty, jsonObject_InputSchema.ToJsonString()));
            }

            return result;
        }
    }
}
