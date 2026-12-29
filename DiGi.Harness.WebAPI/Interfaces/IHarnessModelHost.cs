using System;

namespace DiGi.Harness.WebAPI.Interfaces
{
    /// <summary>
    /// A host that lets users connect models of their own. Implement it next to <see cref="IHarnessHost"/>; a host without it serves none of the routes about them.
    /// <para>The <see cref="Classes.HarnessUser.Id"/> of the host must be the account's e-mail address as the user service knows it, since a stored key opens only for the same account, and <see cref="Classes.HarnessUser.Credential"/> the user's session token.</para>
    /// </summary>
    public interface IHarnessModelHost : IHarnessWebAPIObject
    {
        /// <summary>
        /// Gets the base address of the user service, which holds the users' connections.
        /// </summary>
        Uri UserWebAPIUri { get; }
    }
}
