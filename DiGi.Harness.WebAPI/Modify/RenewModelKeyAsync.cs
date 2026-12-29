using DiGi.Harness.Classes;
using DiGi.Harness.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Seals a key that was stored with an older server secret again with the newest one and sends it to the user service. A failure is logged and changes nothing: the old secret still opens the key.
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="userWebAPIUri">The base address of the user service.</param>
        /// <param name="harnessUser">The signed-in user.</param>
        /// <param name="id">The connection.</param>
        /// <param name="modelKeySecrets">The server secrets.</param>
        /// <param name="version">The number of the secret the stored key was sealed with.</param>
        /// <param name="service">The connection's service.</param>
        /// <param name="key">The opened key.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>True when the key was sealed again and stored.</returns>
        public static async Task<bool> RenewModelKeyAsync(
            this HttpClient? httpClient,
            Uri? userWebAPIUri,
            HarnessUser? harnessUser,
            Guid id,
            ModelKeySecrets? modelKeySecrets,
            int version,
            string? service,
            string? key,
            CancellationToken cancellationToken = default)
        {
            if (harnessUser is null || modelKeySecrets?.Secrets is null || key is null || key.Length <= Constants.Default.KeyHintCharacters * 2)
            {
                return false;
            }

            if (!modelKeySecrets.Secrets.Any(x => x is not null && x.Version > version))
            {
                return false;
            }

            EncryptedModelKey? encryptedModelKey = Harness.Create.EncryptedModelKey(modelKeySecrets, key, harnessUser.Id, id, service);
            if (encryptedModelKey is null)
            {
                return false;
            }

            JsonObject jsonObject = new()
            {
                ["Key"] = new JsonObject
                {
                    ["Encrypted"] = encryptedModelKey.Encrypted,
                    ["Nonce"] = encryptedModelKey.Nonce,
                    ["Version"] = encryptedModelKey.Version,
                    ["Hint"] = key.Substring(key.Length - Constants.Default.KeyHintCharacters),
                },
            };

            UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, harnessUser.Credential, HttpMethod.Post, string.Concat("user/models/", id.ToString("D"), "/status"), jsonObject, cancellationToken).ConfigureAwait(false);
            if (userWebAPIResult.StatusCode != StatusCodes.Status200OK)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the key of the connection {Id} could not be sealed again ({StatusCode}).", id, userWebAPIResult.StatusCode);
                return false;
            }

            return true;
        }
    }
}
