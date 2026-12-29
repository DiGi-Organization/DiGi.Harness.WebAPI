using System.ComponentModel;

namespace DiGi.Harness.WebAPI.Enums
{
    /// <summary>
    /// What the operator lets an account do with the assistant. The numbers are those of the user service.
    /// </summary>
    public enum AssistantAccess
    {
        /// <summary>
        /// Never set; no assistant.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// No assistant.
        /// </summary>
        [Description("Off")] Off = 1,

        /// <summary>
        /// Only models the user connects and pays for.
        /// </summary>
        [Description("OwnModels")] OwnModels = 2,

        /// <summary>
        /// Own models and the models the operator pays for.
        /// </summary>
        [Description("AllModels")] AllModels = 3,
    }
}
