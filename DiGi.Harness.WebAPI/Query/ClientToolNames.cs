using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace DiGi.Harness.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the names of the client tools a page declared with a message (<c>ClientTools</c>): an array whose items are tool names, or tool objects with a <c>name</c> (the Anthropic format of <c>listTools()</c>, so a page can send it as is).
        /// <para>Only the names are read: the description and the input schema the model gets are the host's own (<see cref="Interfaces.IHarnessClientToolHost"/>). A name is 1 to <see cref="Constants.Default.MaxClientToolNameCharacters"/> letters, digits, <c>_</c> or <c>-</c>, unique within the array; at most <see cref="Constants.Default.MaxClientTools"/> items.</para>
        /// </summary>
        /// <param name="jsonNode">The <c>ClientTools</c> value of the request body.</param>
        /// <returns>The names; empty when <paramref name="jsonNode"/> is null; null when it is not a valid declaration (the message answers 400).</returns>
        public static List<string>? ClientToolNames(this JsonNode? jsonNode)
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
            List<string> result = [];
            foreach (JsonNode? jsonNode_Tool in jsonArray)
            {
                JsonValue? jsonValue_Name = jsonNode_Tool is JsonObject jsonObject_Tool ? jsonObject_Tool["name"] as JsonValue : jsonNode_Tool as JsonValue;
                string? name = jsonValue_Name?.TryGetValue(out string? name_Temp) == true ? name_Temp : null;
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

                result.Add(name);
            }

            return result;
        }
    }
}
