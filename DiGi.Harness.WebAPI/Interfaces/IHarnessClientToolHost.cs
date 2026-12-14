using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI.Interfaces
{
    /// <summary>
    /// What a web host provides when its pages may offer client tools: tools that run in the browser, declared by the page with each message (<c>ClientTools</c>), so the model can act on state only the page holds.
    /// <para>The host implements it on the same class as its <see cref="IHarnessHost"/>. A host that does not implement it gets no client tools: the declared ones are ignored. Each accepted definition becomes a <see cref="ClientTool"/> for that turn; a name that collides with a server tool is dropped by the controller.</para>
    /// </summary>
    public interface IHarnessClientToolHost : IHarnessWebAPIObject
    {
        /// <summary>
        /// Chooses which of the tools a page declared are offered to the model for one turn.
        /// </summary>
        /// <param name="httpContext">The request.</param>
        /// <param name="harnessUser">The signed-in user.</param>
        /// <param name="toolDefinitions">The tools the page declared, already checked for a valid name, a description and an object input schema.</param>
        /// <param name="cancellationToken">The token that cancels the choice.</param>
        /// <returns>The accepted definitions (for example those on the host's allowlist); empty to offer none.</returns>
        Task<IReadOnlyList<ToolDefinition>> ClientToolsAsync(HttpContext httpContext, HarnessUser harnessUser, IReadOnlyList<ToolDefinition> toolDefinitions, CancellationToken cancellationToken = default);
    }
}
