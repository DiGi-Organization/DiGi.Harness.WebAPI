using DiGi.Harness.WebAPI.Interfaces;
using System.Text.Json.Nodes;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// The answer of the user service to one request.
    /// </summary>
    public class UserWebAPIResult : IHarnessWebAPIObject, Core.Interfaces.IResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserWebAPIResult"/> class.
        /// </summary>
        /// <param name="statusCode">The HTTP status, or 0 when there was no answer.</param>
        /// <param name="jsonNode">The body of a successful answer, or null.</param>
        public UserWebAPIResult(int statusCode, JsonNode? jsonNode)
        {
            StatusCode = statusCode;
            JsonNode = jsonNode;
        }

        /// <summary>
        /// Gets the HTTP status, or 0 when there was no answer.
        /// </summary>
        public int StatusCode { get; }

        /// <summary>
        /// Gets the body of a successful answer, or null.
        /// </summary>
        public JsonNode? JsonNode { get; }
    }
}
