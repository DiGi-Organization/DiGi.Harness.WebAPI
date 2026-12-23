using DiGi.Harness.Classes;
using DiGi.Harness.Enums;
using DiGi.Harness.Interfaces;
using DiGi.Harness.WebAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness.WebAPI.Classes
{
    // The routes about a user's own models. Served only by a host that implements IHarnessModelHost.
    public partial class HarnessChatController
    {
        /// <summary>
        /// Gets the cloud services a user may connect with a key of their own.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>A JSON array with <c>Name</c>, <c>DisplayName</c> and <c>KeyUri</c> of every service; 401 without a user, 403 for the assistant, 404 when the host serves no own models, 503 when the harness is disabled.</returns>
        [HttpGet("services", Name = $"{nameof(HarnessChatController)}_{nameof(ServicesAsync)}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ServicesAsync(CancellationToken cancellationToken = default)
        {
            (IActionResult? actionResult, HarnessUser? _, Uri? _) = await ModelRefusalAsync(false, null, cancellationToken);
            if (actionResult is not null)
            {
                return actionResult;
            }

            JsonArray jsonArray = [];
            foreach (UserProvider userProvider in harnessConfiguration.UserProviders ?? [])
            {
                if (string.IsNullOrWhiteSpace(userProvider?.Name) || userProvider.Protocol == Protocol.Undefined || !Uri.TryCreate(userProvider.BaseUri, UriKind.Absolute, out Uri? uri) || uri.Scheme != Uri.UriSchemeHttps)
                {
                    continue;
                }

                jsonArray.Add(new JsonObject
                {
                    ["Name"] = userProvider.Name,
                    ["DisplayName"] = userProvider.DisplayName ?? userProvider.Name,
                    ["KeyUri"] = userProvider.KeyUri,
                });
            }

            return Content(jsonArray.ToJsonString(), "application/json");
        }

        /// <summary>
        /// Gets the models a key may use: a new key of a service, which is used for this one call and not kept, or the stored key of a connection.
        /// </summary>
        /// <param name="jsonObject">Either <c>{ "provider", "key" }</c> or <c>{ "id" }</c>.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns><c>{ "Models": [...] }</c>; 400, 401, 403 (the session is not fresh, or the request is the assistant's), 404, 409 (the connection cannot be used), 415, 422 (the service refused the key), 429 (ten an hour), 502 or 503.</returns>
        [HttpPost("models/available", Name = $"{nameof(HarnessChatController)}_{nameof(AvailableModelsAsync)}")]
        [RequestSizeLimit(Constants.Default.MaxUserModelRequestBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> AvailableModelsAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            // A form or plain text never reaches the body; a request without a content type would.
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            (IActionResult? actionResult, HarnessUser? harnessUser, Uri? userWebAPIUri) = await ModelRefusalAsync(true, "available", cancellationToken);
            if (actionResult is not null)
            {
                return actionResult;
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserProvider? userProvider;
            string? key;
            if (Text("id") is string text_Id)
            {
                if (!Guid.TryParse(text_Id, out Guid id))
                {
                    return BadRequest();
                }

                UserModelProviderResult userModelProviderResult = await httpClient.UserModelProviderResultAsync(userWebAPIUri, harnessUser, id, harnessConfiguration.UserProviders, Harness.Create.ModelKeySecrets(), cancellationToken);
                if (userModelProviderResult.ProviderConfiguration is not ProviderConfiguration providerConfiguration)
                {
                    return Refusal(userModelProviderResult.StatusCode, userModelProviderResult.Reason, userModelProviderResult.Message);
                }

                key = providerConfiguration.Key;
                userProvider = harnessConfiguration.UserProviders?.FirstOrDefault(x => x.Protocol == providerConfiguration.Protocol && x.BaseUri == providerConfiguration.BaseUri);
            }
            else
            {
                string? name = Text("provider");
                userProvider = harnessConfiguration.UserProviders?.FirstOrDefault(x => string.Equals(x?.Name, name, StringComparison.Ordinal));
                key = Text("key")?.Trim();
            }

            if (userProvider is null || string.IsNullOrWhiteSpace(key) || key.Length > Constants.Default.MaxKeyCharacters)
            {
                return BadRequest();
            }

            ModelNamesResult modelNamesResult = await httpClient.ModelNamesAsync(userProvider, key, cancellationToken);
            if (modelNamesResult.ModelNames is null)
            {
                return modelNamesResult.ErrorCategory switch
                {
                    ErrorCategory.KeyRefused => Refusal(StatusCodes.Status422UnprocessableEntity, "KeyRefused", "The service refused the key."),
                    ErrorCategory.LimitReached or ErrorCategory.TooManyRequests => Refusal(StatusCodes.Status503ServiceUnavailable, "LimitReached", "The service asks to wait, or the account there has no credit left."),
                    ErrorCategory.Unavailable or ErrorCategory.InvalidConfiguration => Refusal(StatusCodes.Status503ServiceUnavailable, "Unavailable", "The service did not answer."),
                    _ => Refusal(StatusCodes.Status502BadGateway, "UpstreamFault", "The service answered with an error."),
                };
            }

            Response.Headers.CacheControl = "no-store";
            return Content(new JsonObject { ["Models"] = new JsonArray([.. modelNamesResult.ModelNames.Select(x => (JsonNode?)JsonValue.Create(x))]) }.ToJsonString(), "application/json");

            // The page sends lower-case names; a property is found whatever its casing.
            string? Text(string name)
            {
                JsonNode? jsonNode = jsonObject?.FirstOrDefault(x => string.Equals(x.Key, name, StringComparison.OrdinalIgnoreCase)).Value;
                return jsonNode is JsonValue jsonValue && jsonValue.TryGetValue(out string? result) ? result : null;
            }
        }

        /// <summary>
        /// Tests one of the user's connections with one call that carries the assistant's real instructions and tool descriptions, stores the result with the user service and answers it.
        /// <para>The test ends after <see cref="Constants.Default.ModelTestTimeoutSeconds"/> seconds, or when the request is cancelled. While it runs, a space is sent every <see cref="Constants.Default.KeepAliveSeconds"/> seconds ahead of the JSON, so a proxy does not give up on a silent answer.</para>
        /// </summary>
        /// <param name="id">The connection.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns><c>{ "TestResult": n }</c> with the numbers of <c>UserModelTestResult</c>; 401, 403, 404, 409 (the connection cannot be used), 415, 429 (ten an hour) or 503 (the test could not tell: the service's limit).</returns>
        [HttpPost("models/{id:guid}/test", Name = $"{nameof(HarnessChatController)}_{nameof(TestModelAsync)}")]
        [RequestSizeLimit(Constants.Default.MaxUserModelRequestBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> TestModelAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            (IActionResult? actionResult, HarnessUser? harnessUser, Uri? userWebAPIUri) = await ModelRefusalAsync(true, "test", cancellationToken);
            if (actionResult is not null || harnessUser is null)
            {
                return actionResult ?? Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserModelProviderResult userModelProviderResult = await httpClient.UserModelProviderResultAsync(userWebAPIUri, harnessUser, id, harnessConfiguration.UserProviders, Harness.Create.ModelKeySecrets(), cancellationToken);
            if (userModelProviderResult.ProviderConfiguration is not ProviderConfiguration providerConfiguration)
            {
                return Refusal(userModelProviderResult.StatusCode, userModelProviderResult.Reason, userModelProviderResult.Message);
            }

            string? systemPrompt = await harnessHost.SystemPromptAsync(cancellationToken);
            IReadOnlyList<ITool> tools = await harnessHost.ToolsAsync(HttpContext, harnessUser, cancellationToken);
            List<ToolDefinition> toolDefinitions = [.. tools.Select(x => x?.ToolDefinition).OfType<ToolDefinition>()];

            using CancellationTokenSource cancellationTokenSource_Timeout = new(TimeSpan.FromSeconds(Constants.Default.ModelTestTimeoutSeconds), timeProvider);
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, cancellationTokenSource_Timeout.Token);

            bool started = false;
            ModelTestResult modelTestResult;
            try
            {
                Task<ModelTestResult> task = httpClient.TestModelAsync(providerConfiguration, systemPrompt, toolDefinitions, cancellationTokenSource.Token);
                while (!task.IsCompleted)
                {
                    Task task_Delay = Task.Delay(TimeSpan.FromSeconds(Constants.Default.KeepAliveSeconds), timeProvider, cancellationTokenSource.Token);
                    if (await Task.WhenAny(task, task_Delay) == task || task_Delay.IsCanceled)
                    {
                        break;
                    }

                    if (!started)
                    {
                        HttpContext.Features.Get<IHttpResponseBodyFeature>()?.DisableBuffering();
                        Response.StatusCode = StatusCodes.Status200OK;
                        Response.ContentType = "application/json; charset=utf-8";
                        Response.Headers.CacheControl = "no-store, no-transform";
                        Response.Headers["X-Accel-Buffering"] = "no";
                        await Response.StartAsync(cancellationToken);
                        started = true;
                    }

                    // White space ahead of a JSON value is part of no value, so the answer stays one JSON document.
                    await Response.WriteAsync(" ", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                }

                modelTestResult = await task;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Cancel was pressed or the page is closed: the test ends and nothing is stored.
                return new EmptyResult();
            }
            catch (OperationCanceledException) when (cancellationTokenSource_Timeout.IsCancellationRequested)
            {
                modelTestResult = new ModelTestResult(ModelTestOutcome.NoAnswer, ErrorCategory.Unavailable, "The model did not answer in time.");
            }

            if (modelTestResult.ModelTestOutcome != ModelTestOutcome.Undefined)
            {
                UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, harnessUser.Credential, HttpMethod.Post, string.Concat("user/models/", id.ToString("D"), "/status"), new JsonObject { ["TestResult"] = (int)modelTestResult.ModelTestOutcome }, cancellationToken);
                if (userWebAPIResult.StatusCode != StatusCodes.Status200OK)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the test result of the connection {Id} could not be stored ({StatusCode}).", id, userWebAPIResult.StatusCode);
                }
            }

            JsonObject jsonObject = new() { ["TestResult"] = (int)modelTestResult.ModelTestOutcome };
            if (modelTestResult.ModelTestOutcome == ModelTestOutcome.Undefined)
            {
                jsonObject["Reason"] = modelTestResult.ErrorCategory.ToString();
            }

            if (started)
            {
                await Response.WriteAsync(jsonObject.ToJsonString(), cancellationToken);
                return new EmptyResult();
            }

            Response.Headers.CacheControl = "no-store";
            ContentResult result = Content(jsonObject.ToJsonString(), "application/json");
            if (modelTestResult.ModelTestOutcome == ModelTestOutcome.Undefined)
            {
                result.StatusCode = StatusCodes.Status503ServiceUnavailable;
            }

            return result;
        }

        private async Task<(IActionResult? ActionResult, HarnessUser? HarnessUser, Uri? UserWebAPIUri)> ModelRefusalAsync(bool isFreshRequired, string? limitName, CancellationToken cancellationToken)
        {
            if (!harnessConfiguration.Enabled)
            {
                return (StatusCode(StatusCodes.Status503ServiceUnavailable), null, null);
            }

            if (harnessHost is not IHarnessModelHost harnessModelHost)
            {
                return (NotFound(), null, null);
            }

            // Any value closes the routes: the header can only lower what a request may do, so an unknown subject is refused too.
            if (Request.Headers.ContainsKey(Constants.Default.SubjectHeaderName))
            {
                return (Refusal(StatusCodes.Status403Forbidden, "NotForModels", "An AI model cannot do this."), null, null);
            }

            HarnessUser? harnessUser = await harnessHost.UserAsync(HttpContext, cancellationToken);
            if (harnessUser is null)
            {
                return (Unauthorized(), null, null);
            }

            DateTimeOffset now = timeProvider.GetUtcNow();
            if (isFreshRequired)
            {
                HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);
                bool? isFresh = await httpClient.IsSessionFreshAsync(harnessModelHost.UserWebAPIUri, harnessUser.Credential, now, cancellationToken);
                if (isFresh is null)
                {
                    return (Refusal(StatusCodes.Status503ServiceUnavailable, "Unavailable", "Your session could not be checked. Try again."), null, null);
                }

                if (!isFresh.Value)
                {
                    return (Refusal(StatusCodes.Status403Forbidden, "SessionNotFresh", "Sign in again to do this."), null, null);
                }
            }

            if (limitName is not null && !requestLimitStore.TryAddRequest(string.Concat(limitName, "\n", harnessUser.Id), Constants.Default.MaxUserModelRequestsPerHour, now, out TimeSpan retryAfter))
            {
                Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                return (Refusal(StatusCodes.Status429TooManyRequests, "TooManyRequests", "Too many of these this hour. Try again later."), null, null);
            }

            return (null, harnessUser, harnessModelHost.UserWebAPIUri);
        }

        private static ContentResult Refusal(int statusCode, string? reason, string? message)
        {
            return new ContentResult
            {
                StatusCode = statusCode,
                ContentType = "application/json",
                Content = new JsonObject { ["Reason"] = reason, ["Message"] = message }.ToJsonString(),
            };
        }
    }
}
