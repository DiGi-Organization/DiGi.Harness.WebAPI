using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI.Interfaces
{
    /// <summary>
    /// What a web host provides when its pages may offer client tools: tools that run in the browser, so the model can act on state only the page holds.
    /// <para>The page declares tools by name with each message (<c>ClientTools</c>); the host answers with <b>its own</b> definitions for the names it allows, so no text written by the page reaches the model's tool list. The host implements this on the same class as its <see cref="IHarnessHost"/>. A host that does not implement it gets no client tools: the declared names are ignored. Each definition becomes a <see cref="ClientTool"/> for that turn; a name that collides with a server tool, or that the page did not declare, is dropped by the controller.</para>
    /// </summary>
    public interface IHarnessClientToolHost : IHarnessWebAPIObject
    {
        /// <summary>
        /// Returns the host's own definitions of the client tools a page declared, for one turn of a user's request.
        /// <para>A capability allowlist decides who gets client tools at all; unlike <c>Harness.json</c> <c>AllowedUserIds</c>, an empty list means nobody.</para>
        /// </summary>
        /// <param name="httpContext">The request.</param>
        /// <param name="harnessUser">The signed-in user.</param>
        /// <param name="names">The tool names the page declared, already checked (unique, at most <see cref="Constants.Default.MaxClientTools"/>, letters, digits, <c>_</c> and <c>-</c>).</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The host's definitions of the declared names it allows for this user; empty to offer none.</returns>
        Task<IReadOnlyList<ToolDefinition>> ClientToolsAsync(HttpContext httpContext, HarnessUser harnessUser, IReadOnlyList<string> names, CancellationToken cancellationToken = default);
    }
}
