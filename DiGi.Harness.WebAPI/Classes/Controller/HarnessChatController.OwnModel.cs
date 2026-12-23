using DiGi.Harness.Classes;
using DiGi.Harness.Enums;
using DiGi.Harness.WebAPI.Enums;
using DiGi.Harness.WebAPI.Interfaces;
using Microsoft.AspNetCore.Http;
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
    // The chat on a host that implements IHarnessModelHost: who may chat, the account's limits and the turn with an own model.
    public partial class HarnessChatController
    {
        private async Task<IActionResult> ModelHostConfigurationAsync(IHarnessModelHost harnessModelHost, HarnessUser harnessUser, CancellationToken cancellationToken)
        {
            JsonArray jsonArray_Providers = [];
            string? defaultProviderName = null;

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);
            AssistantAccess? assistantAccess = harnessConfiguration.Enabled ? await httpClient.AssistantAccessAsync(harnessModelHost.UserWebAPIUri, harnessUser.Credential, cancellationToken) : null;
            if (assistantAccess is AssistantAccess.OwnModels or AssistantAccess.AllModels)
            {
                if (assistantAccess == AssistantAccess.AllModels)
                {
                    foreach (ProviderConfiguration providerConfiguration in harnessConfiguration.Providers ?? [])
                    {
                        if (providerConfiguration.IsUsable())
                        {
                            jsonArray_Providers.Add(new JsonObject
                            {
                                ["Name"] = providerConfiguration.Name,
                                ["DisplayName"] = providerConfiguration.DisplayName ?? providerConfiguration.Name,
                                ["Model"] = providerConfiguration.Model,
                                ["Service"] = harnessConfiguration.UserProviders.ServiceName(providerConfiguration.BaseUri),
                            });
                        }
                    }

                    defaultProviderName = harnessConfiguration.ProviderConfiguration()?.Name;
                }

                List<OwnModel>? ownModels = await httpClient.OwnModelsAsync(harnessModelHost.UserWebAPIUri, harnessUser.Credential, harnessConfiguration.UserProviders, cancellationToken);
                if (ownModels is null)
                {
                    // Without the list the account's own default is unknown: naming the operator's model instead would change the model silently, and the page would call the user's models removed.
                    return Refusal(StatusCodes.Status503ServiceUnavailable, "Unavailable", "Your models could not be read. Try again.");
                }

                foreach (OwnModel ownModel in ownModels)
                {
                    jsonArray_Providers.Add(new JsonObject
                    {
                        ["Name"] = OwnModelName(ownModel.Id),
                        ["DisplayName"] = OwnModelDisplayName(ownModel),
                        ["Model"] = ownModel.Model,
                        ["Service"] = ownModel.Service,
                        ["ChatOnly"] = ownModel.IsChatOnly,
                        ["NodeId"] = ownModel.NodeId?.ToString("D"),
                        ["Unusable"] = ownModel.UnusableMessage,
                    });
                }

                // The account's own choice comes before the operator's default, also when it cannot be used: the page then says so instead of taking another model.
                OwnModel? ownModel_Default = ownModels.Find(x => x.IsDefault) ?? (defaultProviderName is null ? ownModels.Find(x => x.UnusableMessage is null) : null);
                if (ownModel_Default is not null)
                {
                    defaultProviderName = OwnModelName(ownModel_Default.Id);
                }
            }

            JsonObject jsonObject = new()
            {
                ["Enabled"] = jsonArray_Providers.Count != 0,
                ["DefaultProviderName"] = defaultProviderName,
                ["Providers"] = jsonArray_Providers,
                ["ThinkingVisibilities"] = new JsonArray(nameof(ThinkingVisibility.Full), nameof(ThinkingVisibility.Summary), nameof(ThinkingVisibility.None)),
                ["HourMessages"] = requestLimitStore.RequestCount(MessagesKey(harnessUser), timeProvider.GetUtcNow()),
            };

            return Content(jsonObject.ToJsonString(), "application/json");
        }

        private async Task<(IActionResult? ActionResult, string? ProviderName, string? DisplayName)> ModelHostProviderAsync(IHarnessModelHost harnessModelHost, HarnessUser harnessUser, string? providerName, CancellationToken cancellationToken)
        {
            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            (IActionResult? actionResult, AssistantAccess assistantAccess) = await AccessRefusalAsync(httpClient, harnessModelHost, harnessUser, cancellationToken);
            if (actionResult is not null)
            {
                return (actionResult, null, null);
            }

            bool isEmpty = string.IsNullOrWhiteSpace(providerName);
            bool isOwn = providerName?.StartsWith(Constants.Default.OwnModelPrefix, StringComparison.Ordinal) == true;
            if (isEmpty || isOwn)
            {
                List<OwnModel>? ownModels = await httpClient.OwnModelsAsync(harnessModelHost.UserWebAPIUri, harnessUser.Credential, harnessConfiguration.UserProviders, cancellationToken);
                if (ownModels is null)
                {
                    return (Refusal(StatusCodes.Status503ServiceUnavailable, "Unavailable", "Your models could not be read. Try again."), null, null);
                }

                OwnModel? ownModel;
                if (isOwn)
                {
                    ownModel = ownModels.Find(x => string.Equals(OwnModelName(x.Id), providerName, StringComparison.OrdinalIgnoreCase));
                    if (ownModel is null)
                    {
                        return (Refusal(StatusCodes.Status410Gone, "NotFound", "This model was removed. Choose another one."), null, null);
                    }
                }
                else
                {
                    ownModel = ownModels.Find(x => x.IsDefault);
                    if (ownModel is null && (assistantAccess != AssistantAccess.AllModels || harnessConfiguration.ProviderConfiguration() is null))
                    {
                        // Without DiGi's models and without a usable own model the first one still answers - with its
                        // unusable message (409) below, which names the reason; "You have no model yet" would be wrong.
                        ownModel = ownModels.Find(x => x.UnusableMessage is null);
                        if (ownModel is null && ownModels.Count != 0)
                        {
                            ownModel = ownModels[0];
                        }
                    }
                }

                if (ownModel?.UnusableMessage is string unusableMessage)
                {
                    return (Refusal(StatusCodes.Status409Conflict, ownModel.NodeId is null ? "ServiceRemoved" : "NotCloud", unusableMessage), null, null);
                }

                if (ownModel is not null)
                {
                    return (null, OwnModelName(ownModel.Id), OwnModelDisplayName(ownModel));
                }
            }

            if (assistantAccess != AssistantAccess.AllModels)
            {
                return (Refusal(StatusCodes.Status403Forbidden, "NoDiGiModels", isEmpty ? "You have no model yet. Add one in Settings, Integrations." : "DiGi's models are not part of your access. Choose your own model."), null, null);
            }

            ProviderConfiguration? providerConfiguration = harnessConfiguration.ProviderConfiguration(providerName);
            if (providerConfiguration?.Name is null)
            {
                return (isEmpty ? StatusCode(StatusCodes.Status503ServiceUnavailable) : BadRequest(), null, null);
            }

            return (null, providerConfiguration.Name, providerConfiguration.DisplayName ?? providerConfiguration.Name);
        }

        // Everything one message needs before its turn may start: access, limits, the connection and the count. Every refusal comes before the first model call.
        private async Task<(IActionResult? ActionResult, ProviderConfiguration? ProviderConfiguration, bool IsChatOnly, Func<Usage, CancellationToken, Task<string?>>? Func_Usage)> MessagePermitAsync(IHarnessModelHost harnessModelHost, HarnessUser harnessUser, string? providerName, CancellationToken cancellationToken)
        {
            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);
            Uri userWebAPIUri = harnessModelHost.UserWebAPIUri;
            string? token = harnessUser.Credential;

            (IActionResult? actionResult, AssistantAccess assistantAccess) = await AccessRefusalAsync(httpClient, harnessModelHost, harnessUser, cancellationToken);
            if (actionResult is not null)
            {
                return Refused(actionResult);
            }

            bool isOwn = providerName?.StartsWith(Constants.Default.OwnModelPrefix, StringComparison.Ordinal) == true;
            if (!isOwn && assistantAccess != AssistantAccess.AllModels)
            {
                return Refused(Refusal(StatusCodes.Status403Forbidden, "NoDiGiModels", "DiGi's models are not part of your access. Choose your own model."));
            }

            AssistantLimits? assistantLimits = await httpClient.AssistantLimitsAsync(userWebAPIUri, token, cancellationToken);
            if (assistantLimits is null)
            {
                return Refused(Refusal(StatusCodes.Status503ServiceUnavailable, "Unavailable", "Your limits could not be read. Try again."));
            }

            DateTimeOffset now = timeProvider.GetUtcNow();
            long messagesPerDay = isOwn ? assistantLimits.OwnMessagesPerDay : assistantLimits.MessagesPerDay;
            AssistantUsageCount assistantUsageCount = isOwn ? assistantLimits.AssistantUsageCount_Own : assistantLimits.AssistantUsageCount;
            if (messagesPerDay <= 0 || (!isOwn && assistantLimits.TokensPerDay <= 0))
            {
                return Refused(isOwn
                    ? Refusal(StatusCodes.Status403Forbidden, "DailyLimit", "Your daily limit for your own models is 0. Raise it in Settings, Integrations.")
                    : Refusal(StatusCodes.Status403Forbidden, "NoDiGiModels", "DiGi's models are not open for your account. Choose your own model."));
            }

            if (assistantUsageCount.Messages >= messagesPerDay)
            {
                return Refused(DailyMessagesRefusal(messagesPerDay));
            }

            if (!isOwn && assistantUsageCount.Tokens >= assistantLimits.TokensPerDay)
            {
                return Refused(DailyRefusal("You have used today's tokens for DiGi's models. It continues tomorrow at 00:00 UTC."));
            }

            ProviderConfiguration? providerConfiguration;
            bool isChatOnly = false;
            Guid id = Guid.Empty;
            if (isOwn)
            {
                if (!Guid.TryParse(providerName![Constants.Default.OwnModelPrefix.Length..], out id))
                {
                    return Refused(Refusal(StatusCodes.Status410Gone, "NotFound", "This model was removed. Choose another one."));
                }

                UserModelProviderResult userModelProviderResult = await httpClient.UserModelProviderResultAsync(userWebAPIUri, harnessUser, id, harnessConfiguration.UserProviders, Harness.Create.ModelKeySecrets(), cancellationToken);
                providerConfiguration = userModelProviderResult.ProviderConfiguration;
                if (providerConfiguration is null)
                {
                    // 404 would make the page start a new chat with the same model; 410 says the model itself is gone.
                    return Refused(userModelProviderResult.StatusCode == StatusCodes.Status404NotFound
                        ? Refusal(StatusCodes.Status410Gone, "NotFound", "This model was removed. Choose another one.")
                        : Refusal(userModelProviderResult.StatusCode, userModelProviderResult.Reason, userModelProviderResult.Message));
                }

                isChatOnly = userModelProviderResult.IsChatOnly;
            }
            else
            {
                providerConfiguration = harnessConfiguration.ProviderConfiguration(providerName);
                if (providerConfiguration is null)
                {
                    return Refused(StatusCode(StatusCodes.Status503ServiceUnavailable));
                }
            }

            int messagesPerHour = (int)Math.Min(assistantLimits.MessagesPerHour, int.MaxValue);
            if (!requestLimitStore.TryAddRequest(MessagesKey(harnessUser), messagesPerHour, now, out TimeSpan retryAfter))
            {
                Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                return Refused(Refusal(StatusCodes.Status429TooManyRequests, "HourlyLimit", string.Format(CultureInfo.InvariantCulture, "You have sent the {0} messages an hour allows. Try again in {1} minutes.", messagesPerHour, (int)Math.Ceiling(retryAfter.TotalMinutes))));
            }

            // Counted before the first model call: a message that cannot be counted is not sent.
            AssistantUsageCount? assistantUsageCount_Total = await httpClient.AddAssistantUsageAsync(userWebAPIUri, token, isOwn, 1, 0, cancellationToken);
            if (assistantUsageCount_Total is null)
            {
                return Refused(Refusal(StatusCodes.Status503ServiceUnavailable, "Unavailable", "Today's use could not be counted. Try again."));
            }

            // Another message may have taken the last one since the limits were read.
            if (assistantUsageCount_Total.Messages > messagesPerDay)
            {
                return Refused(DailyMessagesRefusal(messagesPerDay));
            }

            if (isOwn)
            {
                UserWebAPIResult userWebAPIResult = await httpClient.SendUserWebAPIAsync(userWebAPIUri, token, HttpMethod.Post, string.Concat("user/models/", id.ToString("D"), "/status"), new JsonObject { ["Used"] = now }, cancellationToken);
                if (userWebAPIResult.StatusCode != StatusCodes.Status200OK)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the use of the connection {Id} could not be noted ({StatusCode}).", id, userWebAPIResult.StatusCode);
                }
            }

            long tokensPerDay = assistantLimits.TokensPerDay;
            return (null, providerConfiguration, isChatOnly, AddTokensAsync);

            // The tokens are spent whether or not the turn is cancelled meanwhile, so the count does not follow the turn's token.
            async Task<string?> AddTokensAsync(Usage usage, CancellationToken cancellationToken_Usage)
            {
                long tokens = (long)usage.InputTokens + usage.OutputTokens + usage.CacheReadInputTokens + usage.CacheCreationInputTokens;
                AssistantUsageCount? assistantUsageCount_Usage = await httpClient.AddAssistantUsageAsync(userWebAPIUri, token, isOwn, 0, tokens, CancellationToken.None);

                // Own models have no token budget; their count is for the user's information.
                if (isOwn)
                {
                    return null;
                }

                if (assistantUsageCount_Usage is null)
                {
                    return "Today's use could not be counted, so the answer stops here.";
                }

                return assistantUsageCount_Usage.Tokens >= tokensPerDay ? "You have used today's tokens for DiGi's models. It continues tomorrow at 00:00 UTC." : null;
            }

            (IActionResult?, ProviderConfiguration?, bool, Func<Usage, CancellationToken, Task<string?>>?) Refused(IActionResult actionResult_Refused)
            {
                return (actionResult_Refused, null, false, null);
            }

            IActionResult DailyMessagesRefusal(long limit)
            {
                return DailyRefusal(string.Format(CultureInfo.InvariantCulture, "You have used today's {0} messages with {1}. It continues tomorrow at 00:00 UTC.", limit, isOwn ? "your own models" : "DiGi's models"));
            }

            IActionResult DailyRefusal(string message)
            {
                DateTimeOffset now_Utc = timeProvider.GetUtcNow().ToUniversalTime();
                TimeSpan timeSpan = TimeSpan.FromDays(1) - now_Utc.TimeOfDay;
                Response.Headers.RetryAfter = ((int)Math.Ceiling(timeSpan.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                return Refusal(StatusCodes.Status429TooManyRequests, "DailyLimit", message);
            }
        }

        private static async Task<(IActionResult? ActionResult, AssistantAccess AssistantAccess)> AccessRefusalAsync(HttpClient httpClient, IHarnessModelHost harnessModelHost, HarnessUser harnessUser, CancellationToken cancellationToken)
        {
            AssistantAccess? assistantAccess = await httpClient.AssistantAccessAsync(harnessModelHost.UserWebAPIUri, harnessUser.Credential, cancellationToken);
            if (assistantAccess is null)
            {
                return (Refusal(StatusCodes.Status503ServiceUnavailable, "Unavailable", "Your access to the assistant could not be checked. Try again."), AssistantAccess.Undefined);
            }

            return assistantAccess is AssistantAccess.OwnModels or AssistantAccess.AllModels
                ? (null, assistantAccess.Value)
                : (Refusal(StatusCodes.Status403Forbidden, "NoAccess", "The assistant is not turned on for your account."), assistantAccess.Value);
        }

        private static string MessagesKey(HarnessUser harnessUser)
        {
            return string.Concat("messages\n", harnessUser.Id);
        }

        private static string OwnModelName(Guid id)
        {
            return string.Concat(Constants.Default.OwnModelPrefix, id.ToString("D"));
        }

        private static string OwnModelDisplayName(OwnModel ownModel)
        {
            string name = new([.. ownModel.Name.Where(x => !char.IsControl(x))]);
            if (name.Length > Constants.Default.MaxOwnModelNameCharacters)
            {
                int length = Constants.Default.MaxOwnModelNameCharacters;
                name = name[..(char.IsHighSurrogate(name[length - 1]) ? length - 1 : length)];
            }

            return string.Concat(name, " (", ownModel.Service, ")");
        }
    }
}
