using DiGi.Harness.WebAPI.Classes;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Sends one request to the user service as the signed-in user.
        /// <para>Neither the token nor a body is logged: an answer can hold a sealed key.</para>
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="userWebAPIUri">The base address of the user service.</param>
        /// <param name="token">The user's session token.</param>
        /// <param name="httpMethod">The method.</param>
        /// <param name="path">The path under the base address, such as <c>user/models</c>.</param>
        /// <param name="jsonNode">The body, or null for none.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The status, 0 when there was no answer, and the body of a successful one.</returns>
        public static async Task<UserWebAPIResult> SendUserWebAPIAsync(this HttpClient? httpClient, Uri? userWebAPIUri, string? token, HttpMethod httpMethod, string path, JsonNode? jsonNode, CancellationToken cancellationToken = default)
        {
            if (httpClient is null || userWebAPIUri is null || string.IsNullOrWhiteSpace(token))
            {
                return new UserWebAPIResult(0, null);
            }

            using HttpRequestMessage httpRequestMessage = new(httpMethod, new Uri(string.Concat(userWebAPIUri.AbsoluteUri.TrimEnd('/'), "/", path)));
            httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (jsonNode is not null)
            {
                httpRequestMessage.Content = new StringContent(jsonNode.ToJsonString(), Encoding.UTF8, "application/json");
            }

            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(Constants.Default.UserWebAPITimeoutSeconds));

            try
            {
                using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token).ConfigureAwait(false);
                int statusCode = (int)httpResponseMessage.StatusCode;
                if (!httpResponseMessage.IsSuccessStatusCode)
                {
                    return new UserWebAPIResult(statusCode, null);
                }

                string text = await httpResponseMessage.Content.TextAsync(Constants.Default.MaxUserWebAPIResponseBytes, cancellationTokenSource.Token).ConfigureAwait(false);
                return new UserWebAPIResult(statusCode, string.IsNullOrWhiteSpace(text) ? null : JsonNode.Parse(text));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException or IOException or JsonException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the user service did not answer {Method} {Path} ({Error}).", httpMethod.Method, path, exception.GetType().Name);
                return new UserWebAPIResult(0, null);
            }
        }
    }
}
