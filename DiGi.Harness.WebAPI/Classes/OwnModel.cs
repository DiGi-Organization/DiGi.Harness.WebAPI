using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Interfaces;
using System;

namespace DiGi.Harness.WebAPI.Classes
{
    /// <summary>
    /// One of a user's connections that the chat can offer: a model at a cloud service that is on the list. It holds no key.
    /// </summary>
    public class OwnModel : IHarnessWebAPIObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OwnModel"/> class.
        /// </summary>
        /// <param name="id">The connection.</param>
        /// <param name="name">The name the user gave it.</param>
        /// <param name="model">The model's name at the service.</param>
        /// <param name="userProvider">The service.</param>
        /// <param name="isDefault">Whether it is the account's default model.</param>
        /// <param name="isChatOnly">Whether its test showed that it cannot use tools.</param>
        public OwnModel(Guid id, string name, string model, UserProvider userProvider, bool isDefault, bool isChatOnly)
        {
            Id = id;
            Name = name;
            Model = model;
            UserProvider = userProvider;
            IsDefault = isDefault;
            IsChatOnly = isChatOnly;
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
        /// Gets the service.
        /// </summary>
        public UserProvider UserProvider { get; }

        /// <summary>
        /// Gets a value indicating whether it is the account's default model.
        /// </summary>
        public bool IsDefault { get; }

        /// <summary>
        /// Gets a value indicating whether its test showed that it cannot use tools.
        /// </summary>
        public bool IsChatOnly { get; }
    }
}
