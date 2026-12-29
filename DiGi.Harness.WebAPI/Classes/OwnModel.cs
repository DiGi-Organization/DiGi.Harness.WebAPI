using DiGi.Harness.WebAPI.Interfaces;
using System;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// One of a user's connections as the chat lists it: a model at a cloud service, or one that cannot be used with the reason. It holds no key.
    /// </summary>
    public class OwnModel : IHarnessWebAPIObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OwnModel"/> class.
        /// </summary>
        /// <param name="id">The connection.</param>
        /// <param name="name">The name the user gave it.</param>
        /// <param name="model">The model's name at the service.</param>
        /// <param name="service">The service, as shown to the user.</param>
        /// <param name="isDefault">Whether it is the account's default model.</param>
        /// <param name="isChatOnly">Whether its test showed that it cannot use tools.</param>
        /// <param name="nodeId">The machine of a model on a computer, or null for a cloud service.</param>
        /// <param name="unusableMessage">Why the chat cannot use it, or null when it can.</param>
        public OwnModel(
            Guid id,
            string name,
            string model,
            string service,
            bool isDefault,
            bool isChatOnly,
            Guid? nodeId = null,
            string? unusableMessage = null)
        {
            Id = id;
            Name = name;
            Model = model;
            Service = service;
            IsDefault = isDefault;
            IsChatOnly = isChatOnly;
            NodeId = nodeId;
            UnusableMessage = unusableMessage;
        }

        /// <summary>
        /// Gets the connection.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets the name the user gave the connection.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the model's name at the service.
        /// </summary>
        public string Model { get; }

        /// <summary>
        /// Gets the service, as shown to the user.
        /// </summary>
        public string Service { get; }

        /// <summary>
        /// Gets a value indicating whether it is the account's default model.
        /// </summary>
        public bool IsDefault { get; }

        /// <summary>
        /// Gets a value indicating whether its test showed that it cannot use tools.
        /// </summary>
        public bool IsChatOnly { get; }

        /// <summary>
        /// Gets the machine of a model on a computer, or null for a cloud service.
        /// </summary>
        public Guid? NodeId { get; }

        /// <summary>
        /// Gets why the chat cannot use it, or null when it can.
        /// </summary>
        public string? UnusableMessage { get; }
    }
}
