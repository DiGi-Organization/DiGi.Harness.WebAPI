#### [DiGi\.Harness\.WebAPI](DiGi.Harness.WebAPI.Overview.md 'DiGi\.Harness\.WebAPI\.Overview')

## DiGi\.Harness\.WebAPI Namespace
### Classes

<a name='DiGi.Harness.WebAPI.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken)'></a>

## Create\.UserModelProviderResultAsync\(this HttpClient, Uri, HarnessUser, Guid, IEnumerable\<UserProvider\>, ModelKeySecrets, CancellationToken\) Method

Opens one of a user's connections for one use: reads it and its sealed key from the user service, opens the key and builds the provider\. A key sealed with an older server secret is sealed again with the newest one\.

Only a connection to a cloud service on the list of [userProviders](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken).userProviders 'DiGi\.Harness\.WebAPI\.Create\.UserModelProviderResultAsync\(this System\.Net\.Http\.HttpClient, System\.Uri, DiGi\.Harness\.WebAPI\.Classes\.HarnessUser, System\.Guid, System\.Collections\.Generic\.IEnumerable\<DiGi\.Harness\.Classes\.UserProvider\>, DiGi\.Harness\.Classes\.ModelKeySecrets, System\.Threading\.CancellationToken\)\.userProviders') can be opened.

```csharp
public static System.Threading.Tasks.Task<DiGi.Harness.WebAPI.Classes.UserModelProviderResult> UserModelProviderResultAsync(this System.Net.Http.HttpClient? httpClient, System.Uri? userWebAPIUri, DiGi.Harness.WebAPI.Classes.HarnessUser? harnessUser, System.Guid id, System.Collections.Generic.IEnumerable<DiGi.Harness.Classes.UserProvider>? userProviders, DiGi.Harness.Classes.ModelKeySecrets? modelKeySecrets, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client; it must not follow redirects\.

<a name='DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken).userWebAPIUri'></a>

`userWebAPIUri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The base address of the user service\.

<a name='DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken).harnessUser'></a>

`harnessUser` [HarnessUser](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser')

The signed\-in user\.

<a name='DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The connection\.

<a name='DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken).userProviders'></a>

`userProviders` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Harness\.Classes\.UserProvider](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.userprovider 'DiGi\.Harness\.Classes\.UserProvider')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The services a user may connect\.

<a name='DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken).modelKeySecrets'></a>

`modelKeySecrets` [DiGi\.Harness\.Classes\.ModelKeySecrets](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.modelkeysecrets 'DiGi\.Harness\.Classes\.ModelKeySecrets')

The server secrets that open the keys, or null when the server has none\.

<a name='DiGi.Harness.WebAPI.Create.UserModelProviderResultAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,DiGi.Harness.Classes.ModelKeySecrets,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[UserModelProviderResult](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.UserModelProviderResult 'DiGi\.Harness\.WebAPI\.Classes\.UserModelProviderResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The provider, or the status, reason and message to answer with\.

<a name='DiGi.Harness.WebAPI.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.Harness.WebAPI.Modify.Add(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Classes.ChatSession)'></a>

## Modify\.Add\(this ChatSessionStore, ChatSession\) Method

Adds a session to the store; when its owner then holds more than [MaxSessionsPerUser](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore.MaxSessionsPerUser 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore\.MaxSessionsPerUser') sessions, removes that owner's least recently used ones \(even mid\-turn\) and closes them \([Close\(this ChatSession\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.Close(thisDiGi.Harness.WebAPI.Classes.ChatSession) 'DiGi\.Harness\.WebAPI\.Modify\.Close\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSession\)')\)\.

```csharp
public static bool Add(this DiGi.Harness.WebAPI.Classes.ChatSessionStore? chatSessionStore, DiGi.Harness.WebAPI.Classes.ChatSession? chatSession);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.Add(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Classes.ChatSession).chatSessionStore'></a>

`chatSessionStore` [ChatSessionStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore')

The store\.

<a name='DiGi.Harness.WebAPI.Modify.Add(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Classes.ChatSession).chatSession'></a>

`chatSession` [ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession')

The session to add\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the session was added\.

<a name='DiGi.Harness.WebAPI.Modify.AddAssistantUsageAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,bool,long,long,System.Threading.CancellationToken)'></a>

## Modify\.AddAssistantUsageAsync\(this HttpClient, Uri, string, bool, long, long, CancellationToken\) Method

Adds to today's count of the account's use of the assistant\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Harness.WebAPI.Classes.AssistantUsageCount?> AddAssistantUsageAsync(this System.Net.Http.HttpClient? httpClient, System.Uri? userWebAPIUri, string? token, bool ownModel, long messages, long tokens, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.AddAssistantUsageAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,bool,long,long,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client; it must not follow redirects\.

<a name='DiGi.Harness.WebAPI.Modify.AddAssistantUsageAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,bool,long,long,System.Threading.CancellationToken).userWebAPIUri'></a>

`userWebAPIUri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The base address of the user service\.

<a name='DiGi.Harness.WebAPI.Modify.AddAssistantUsageAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,bool,long,long,System.Threading.CancellationToken).token'></a>

`token` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user's session token\.

<a name='DiGi.Harness.WebAPI.Modify.AddAssistantUsageAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,bool,long,long,System.Threading.CancellationToken).ownModel'></a>

`ownModel` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the use is of an own model\.

<a name='DiGi.Harness.WebAPI.Modify.AddAssistantUsageAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,bool,long,long,System.Threading.CancellationToken).messages'></a>

`messages` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The messages to add\.

<a name='DiGi.Harness.WebAPI.Modify.AddAssistantUsageAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,bool,long,long,System.Threading.CancellationToken).tokens'></a>

`tokens` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The tokens to add\.

<a name='DiGi.Harness.WebAPI.Modify.AddAssistantUsageAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,bool,long,long,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[AssistantUsageCount](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantUsageCount 'DiGi\.Harness\.WebAPI\.Classes\.AssistantUsageCount')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
Today's totals after the addition, or null when it could not be counted\.

<a name='DiGi.Harness.WebAPI.Modify.Answer(thisDiGi.Harness.WebAPI.Classes.ChatSession,DiGi.Harness.Classes.ToolResultContent)'></a>

## Modify\.Answer\(this ChatSession, ToolResultContent\) Method

Hands a page's answer to the client tool call waiting for it \([ClientToolCalls](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession.ClientToolCalls 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession\.ClientToolCalls'), keyed by [DiGi\.Harness\.Classes\.ToolResultContent\.ToolUseId](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.toolresultcontent.tooluseid 'DiGi\.Harness\.Classes\.ToolResultContent\.ToolUseId')\)\.

```csharp
public static DiGi.Harness.WebAPI.Enums.ClientToolAnswer Answer(this DiGi.Harness.WebAPI.Classes.ChatSession? chatSession, DiGi.Harness.Classes.ToolResultContent? toolResultContent);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.Answer(thisDiGi.Harness.WebAPI.Classes.ChatSession,DiGi.Harness.Classes.ToolResultContent).chatSession'></a>

`chatSession` [ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession')

The session owning the call\.

<a name='DiGi.Harness.WebAPI.Modify.Answer(thisDiGi.Harness.WebAPI.Classes.ChatSession,DiGi.Harness.Classes.ToolResultContent).toolResultContent'></a>

`toolResultContent` [DiGi\.Harness\.Classes\.ToolResultContent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.toolresultcontent 'DiGi\.Harness\.Classes\.ToolResultContent')

The answer: the tool\-use id, the result text and whether the tool failed\.

#### Returns
[ClientToolAnswer](DiGi.Harness.WebAPI.Enums.md#DiGi.Harness.WebAPI.Enums.ClientToolAnswer 'DiGi\.Harness\.WebAPI\.Enums\.ClientToolAnswer')  
[Accepted](DiGi.Harness.WebAPI.Enums.md#DiGi.Harness.WebAPI.Enums.ClientToolAnswer.Accepted 'DiGi\.Harness\.WebAPI\.Enums\.ClientToolAnswer\.Accepted') when handed over; [Answered](DiGi.Harness.WebAPI.Enums.md#DiGi.Harness.WebAPI.Enums.ClientToolAnswer.Answered 'DiGi\.Harness\.WebAPI\.Enums\.ClientToolAnswer\.Answered') when the call already has a result; [Unknown](DiGi.Harness.WebAPI.Enums.md#DiGi.Harness.WebAPI.Enums.ClientToolAnswer.Unknown 'DiGi\.Harness\.WebAPI\.Enums\.ClientToolAnswer\.Unknown') when no call of that id is waiting \(never made, timed out or cancelled\); [Undefined](DiGi.Harness.WebAPI.Enums.md#DiGi.Harness.WebAPI.Enums.ClientToolAnswer.Undefined 'DiGi\.Harness\.WebAPI\.Enums\.ClientToolAnswer\.Undefined') when the session, the answer or its id is missing\.

<a name='DiGi.Harness.WebAPI.Modify.Close(thisDiGi.Harness.WebAPI.Classes.ChatSession)'></a>

## Modify\.Close\(this ChatSession\) Method

Marks a session as closed by cancelling [Closed](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession.Closed 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession\.Closed'): a client tool call still waiting for the page ends with an error result instead of waiting for a page that can no longer reach the session\.

Called whenever a session leaves the store: deleted by its owner, evicted by a newer session of the same user (even mid-turn) or removed after its idle timeout.

```csharp
public static bool Close(this DiGi.Harness.WebAPI.Classes.ChatSession? chatSession);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.Close(thisDiGi.Harness.WebAPI.Classes.ChatSession).chatSession'></a>

`chatSession` [ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession')

The session\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the session was open until this call\.

<a name='DiGi.Harness.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection)'></a>

## Modify\.InitializeAsync\(this IServiceCollection\) Method

Registers the harness services: the [DiGi\.Harness\.Classes\.HarnessConfiguration](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.harnessconfiguration 'DiGi\.Harness\.Classes\.HarnessConfiguration') loaded from `Harness.json`, the in\-memory [ChatSessionStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore'), [System\.TimeProvider\.System](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider.system 'System\.TimeProvider\.System') when none is registered, and the named HTTP client used for model requests \(its timeout from the configuration, and no redirects\)\.

The host also registers its [IHarnessHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessHost'); without one the chat controller cannot be activated. Found by reflection by DiGi.WebAPI.WindowsService (a type named `Modify` with a public static `InitializeAsync(IServiceCollection)`).

```csharp
public static System.Threading.Tasks.Task InitializeAsync(this Microsoft.Extensions.DependencyInjection.IServiceCollection serviceCollection);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection).serviceCollection'></a>

`serviceCollection` [Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection')

The service collection of the host\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that completes when the services are registered\.

<a name='DiGi.Harness.WebAPI.Modify.Remove(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string)'></a>

## Modify\.Remove\(this ChatSessionStore, string, string\) Method

Removes a session owned by a user\.

```csharp
public static bool Remove(this DiGi.Harness.WebAPI.Classes.ChatSessionStore? chatSessionStore, string? id, string? ownerId);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.Remove(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string).chatSessionStore'></a>

`chatSessionStore` [ChatSessionStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore')

The store\.

<a name='DiGi.Harness.WebAPI.Modify.Remove(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session id\.

<a name='DiGi.Harness.WebAPI.Modify.Remove(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string).ownerId'></a>

`ownerId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the requesting user; a session of another user is not removed\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the session was removed; its waiting client tool calls are then answered with an error \([Close\(this ChatSession\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.Close(thisDiGi.Harness.WebAPI.Classes.ChatSession) 'DiGi\.Harness\.WebAPI\.Modify\.Close\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSession\)')\)\.

<a name='DiGi.Harness.WebAPI.Modify.RemoveExpired(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,System.DateTimeOffset)'></a>

## Modify\.RemoveExpired\(this ChatSessionStore, DateTimeOffset\) Method

Removes every session idle for longer than [IdleTimeout](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore.IdleTimeout 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore\.IdleTimeout'), except one whose turn is still running, and closes them \([Close\(this ChatSession\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.Close(thisDiGi.Harness.WebAPI.Classes.ChatSession) 'DiGi\.Harness\.WebAPI\.Modify\.Close\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSession\)')\)\.

```csharp
public static int RemoveExpired(this DiGi.Harness.WebAPI.Classes.ChatSessionStore? chatSessionStore, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.RemoveExpired(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,System.DateTimeOffset).chatSessionStore'></a>

`chatSessionStore` [ChatSessionStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore')

The store\.

<a name='DiGi.Harness.WebAPI.Modify.RemoveExpired(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The number of sessions removed\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken)'></a>

## Modify\.RenewModelKeyAsync\(this HttpClient, Uri, HarnessUser, Guid, ModelKeySecrets, int, string, string, CancellationToken\) Method

Seals a key that was stored with an older server secret again with the newest one and sends it to the user service\. A failure is logged and changes nothing: the old secret still opens the key\.

```csharp
public static System.Threading.Tasks.Task<bool> RenewModelKeyAsync(this System.Net.Http.HttpClient? httpClient, System.Uri? userWebAPIUri, DiGi.Harness.WebAPI.Classes.HarnessUser? harnessUser, System.Guid id, DiGi.Harness.Classes.ModelKeySecrets? modelKeySecrets, int version, string? service, string? key, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client; it must not follow redirects\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).userWebAPIUri'></a>

`userWebAPIUri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The base address of the user service\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).harnessUser'></a>

`harnessUser` [HarnessUser](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser')

The signed\-in user\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The connection\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).modelKeySecrets'></a>

`modelKeySecrets` [DiGi\.Harness\.Classes\.ModelKeySecrets](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.modelkeysecrets 'DiGi\.Harness\.Classes\.ModelKeySecrets')

The server secrets\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).version'></a>

`version` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the secret the stored key was sealed with\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).service'></a>

`service` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The connection's service\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The opened key\.

<a name='DiGi.Harness.WebAPI.Modify.RenewModelKeyAsync(thisSystem.Net.Http.HttpClient,System.Uri,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Guid,DiGi.Harness.Classes.ModelKeySecrets,int,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the key was sealed again and stored\.

<a name='DiGi.Harness.WebAPI.Modify.SendUserWebAPIAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Net.Http.HttpMethod,string,System.Text.Json.Nodes.JsonNode,System.Threading.CancellationToken)'></a>

## Modify\.SendUserWebAPIAsync\(this HttpClient, Uri, string, HttpMethod, string, JsonNode, CancellationToken\) Method

Sends one request to the user service as the signed\-in user\.

Neither the token nor a body is logged: an answer can hold a sealed key.

```csharp
public static System.Threading.Tasks.Task<DiGi.Harness.WebAPI.Classes.UserWebAPIResult> SendUserWebAPIAsync(this System.Net.Http.HttpClient? httpClient, System.Uri? userWebAPIUri, string? token, System.Net.Http.HttpMethod httpMethod, string path, System.Text.Json.Nodes.JsonNode? jsonNode, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.SendUserWebAPIAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Net.Http.HttpMethod,string,System.Text.Json.Nodes.JsonNode,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client; it must not follow redirects\.

<a name='DiGi.Harness.WebAPI.Modify.SendUserWebAPIAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Net.Http.HttpMethod,string,System.Text.Json.Nodes.JsonNode,System.Threading.CancellationToken).userWebAPIUri'></a>

`userWebAPIUri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The base address of the user service\.

<a name='DiGi.Harness.WebAPI.Modify.SendUserWebAPIAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Net.Http.HttpMethod,string,System.Text.Json.Nodes.JsonNode,System.Threading.CancellationToken).token'></a>

`token` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user's session token\.

<a name='DiGi.Harness.WebAPI.Modify.SendUserWebAPIAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Net.Http.HttpMethod,string,System.Text.Json.Nodes.JsonNode,System.Threading.CancellationToken).httpMethod'></a>

`httpMethod` [System\.Net\.Http\.HttpMethod](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpmethod 'System\.Net\.Http\.HttpMethod')

The method\.

<a name='DiGi.Harness.WebAPI.Modify.SendUserWebAPIAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Net.Http.HttpMethod,string,System.Text.Json.Nodes.JsonNode,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path under the base address, such as `user/models`\.

<a name='DiGi.Harness.WebAPI.Modify.SendUserWebAPIAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Net.Http.HttpMethod,string,System.Text.Json.Nodes.JsonNode,System.Threading.CancellationToken).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The body, or null for none\.

<a name='DiGi.Harness.WebAPI.Modify.SendUserWebAPIAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Net.Http.HttpMethod,string,System.Text.Json.Nodes.JsonNode,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[UserWebAPIResult](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.UserWebAPIResult 'DiGi\.Harness\.WebAPI\.Classes\.UserWebAPIResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The status, 0 when there was no answer, and the body of a successful one\.

<a name='DiGi.Harness.WebAPI.Modify.TryAddRequest(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,int,System.DateTimeOffset,System.TimeSpan)'></a>

## Modify\.TryAddRequest\(this RequestLimitStore, string, int, DateTimeOffset, TimeSpan\) Method

Counts one request against a limit of so many in any hour\.

```csharp
public static bool TryAddRequest(this DiGi.Harness.WebAPI.Classes.RequestLimitStore? requestLimitStore, string? key, int limit, System.DateTimeOffset now, out System.TimeSpan retryAfter);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.TryAddRequest(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,int,System.DateTimeOffset,System.TimeSpan).requestLimitStore'></a>

`requestLimitStore` [RequestLimitStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.RequestLimitStore 'DiGi\.Harness\.WebAPI\.Classes\.RequestLimitStore')

The counts\.

<a name='DiGi.Harness.WebAPI.Modify.TryAddRequest(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,int,System.DateTimeOffset,System.TimeSpan).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The limit and the account\.

<a name='DiGi.Harness.WebAPI.Modify.TryAddRequest(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,int,System.DateTimeOffset,System.TimeSpan).limit'></a>

`limit` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most requests in an hour\.

<a name='DiGi.Harness.WebAPI.Modify.TryAddRequest(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,int,System.DateTimeOffset,System.TimeSpan).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The moment of the request\.

<a name='DiGi.Harness.WebAPI.Modify.TryAddRequest(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,int,System.DateTimeOffset,System.TimeSpan).retryAfter'></a>

`retryAfter` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

When the request is refused, how long until the next one is taken; otherwise zero\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the request is within the limit and is now counted; a refused request is not counted\.

<a name='DiGi.Harness.WebAPI.Modify.WriteServerSentEventAsync(thisMicrosoft.AspNetCore.Http.HttpResponse,string,System.Threading.CancellationToken)'></a>

## Modify\.WriteServerSentEventAsync\(this HttpResponse, string, CancellationToken\) Method

Writes one server\-sent event to a response and flushes it, so the client receives it at once\.

A [data](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.WriteServerSentEventAsync(thisMicrosoft.AspNetCore.Http.HttpResponse,string,System.Threading.CancellationToken).data 'DiGi\.Harness\.WebAPI\.Modify\.WriteServerSentEventAsync\(this Microsoft\.AspNetCore\.Http\.HttpResponse, string, System\.Threading\.CancellationToken\)\.data') of null writes a comment line (`: keep-alive`) that keeps an idle stream open through proxies. Data must be a single line (compact JSON).

```csharp
public static System.Threading.Tasks.Task WriteServerSentEventAsync(this Microsoft.AspNetCore.Http.HttpResponse httpResponse, string? data, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Modify.WriteServerSentEventAsync(thisMicrosoft.AspNetCore.Http.HttpResponse,string,System.Threading.CancellationToken).httpResponse'></a>

`httpResponse` [Microsoft\.AspNetCore\.Http\.HttpResponse](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpresponse 'Microsoft\.AspNetCore\.Http\.HttpResponse')

The response, already started with `text/event-stream`\.

<a name='DiGi.Harness.WebAPI.Modify.WriteServerSentEventAsync(thisMicrosoft.AspNetCore.Http.HttpResponse,string,System.Threading.CancellationToken).data'></a>

`data` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The event data, or null for a keep\-alive comment\.

<a name='DiGi.Harness.WebAPI.Modify.WriteServerSentEventAsync(thisMicrosoft.AspNetCore.Http.HttpResponse,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the write\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that completes when the event is flushed\.

<a name='DiGi.Harness.WebAPI.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Harness.WebAPI.Query.AssistantAccessAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken)'></a>

## Query\.AssistantAccessAsync\(this HttpClient, Uri, string, CancellationToken\) Method

Asks the user service what the operator lets the account do with the assistant\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<DiGi.Harness.WebAPI.Enums.AssistantAccess>> AssistantAccessAsync(this System.Net.Http.HttpClient? httpClient, System.Uri? userWebAPIUri, string? token, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.AssistantAccessAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client; it must not follow redirects\.

<a name='DiGi.Harness.WebAPI.Query.AssistantAccessAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken).userWebAPIUri'></a>

`userWebAPIUri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The base address of the user service\.

<a name='DiGi.Harness.WebAPI.Query.AssistantAccessAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken).token'></a>

`token` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user's session token\.

<a name='DiGi.Harness.WebAPI.Query.AssistantAccessAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[AssistantAccess](DiGi.Harness.WebAPI.Enums.md#DiGi.Harness.WebAPI.Enums.AssistantAccess 'DiGi\.Harness\.WebAPI\.Enums\.AssistantAccess')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The setting, [Undefined](DiGi.Harness.WebAPI.Enums.md#DiGi.Harness.WebAPI.Enums.AssistantAccess.Undefined 'DiGi\.Harness\.WebAPI\.Enums\.AssistantAccess\.Undefined') for a number that is not known, or null when it could not be read\. Everything but the two values that open a model refuses the chat\.

<a name='DiGi.Harness.WebAPI.Query.AssistantLimitsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken)'></a>

## Query\.AssistantLimitsAsync\(this HttpClient, Uri, string, CancellationToken\) Method

Reads the account's limits of the assistant and today's use\. The user service has already applied the user's own lower value\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Harness.WebAPI.Classes.AssistantLimits?> AssistantLimitsAsync(this System.Net.Http.HttpClient? httpClient, System.Uri? userWebAPIUri, string? token, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.AssistantLimitsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client; it must not follow redirects\.

<a name='DiGi.Harness.WebAPI.Query.AssistantLimitsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken).userWebAPIUri'></a>

`userWebAPIUri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The base address of the user service\.

<a name='DiGi.Harness.WebAPI.Query.AssistantLimitsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken).token'></a>

`token` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user's session token\.

<a name='DiGi.Harness.WebAPI.Query.AssistantLimitsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[AssistantLimits](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantLimits 'DiGi\.Harness\.WebAPI\.Classes\.AssistantLimits')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The limits, or null when any of the four limits or either count is missing: an unreadable value refuses, it never defaults\.

<a name='DiGi.Harness.WebAPI.Query.ChatSession(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string,System.DateTimeOffset)'></a>

## Query\.ChatSession\(this ChatSessionStore, string, string, DateTimeOffset\) Method

Finds a session owned by a user that has not expired\.

A session of another user answers like a missing one, so a client cannot tell foreign session ids from unknown ones.

```csharp
public static DiGi.Harness.WebAPI.Classes.ChatSession? ChatSession(this DiGi.Harness.WebAPI.Classes.ChatSessionStore? chatSessionStore, string? id, string? ownerId, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.ChatSession(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string,System.DateTimeOffset).chatSessionStore'></a>

`chatSessionStore` [ChatSessionStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore')

The store\.

<a name='DiGi.Harness.WebAPI.Query.ChatSession(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string,System.DateTimeOffset).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session id\.

<a name='DiGi.Harness.WebAPI.Query.ChatSession(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string,System.DateTimeOffset).ownerId'></a>

`ownerId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the requesting user\.

<a name='DiGi.Harness.WebAPI.Query.ChatSession(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time, compared with [LastActivity](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession.LastActivity 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession\.LastActivity') plus [IdleTimeout](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore.IdleTimeout 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore\.IdleTimeout')\.

#### Returns
[ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession')  
The session, or null when it is missing, foreign or expired\.

<a name='DiGi.Harness.WebAPI.Query.ClientToolNames(thisSystem.Text.Json.Nodes.JsonNode)'></a>

## Query\.ClientToolNames\(this JsonNode\) Method

Reads the names of the client tools a page declared with a message \(`ClientTools`\): an array whose items are tool names, or tool objects with a `name` \(the Anthropic format of `listTools()`, so a page can send it as is\)\.

Only the names are read: the description and the input schema the model gets are the host's own ([IHarnessClientToolHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessClientToolHost')). A name is 1 to [MaxClientToolNameCharacters](DiGi.Harness.WebAPI.Constants.md#DiGi.Harness.WebAPI.Constants.Default.MaxClientToolNameCharacters 'DiGi\.Harness\.WebAPI\.Constants\.Default\.MaxClientToolNameCharacters') letters, digits, `_` or `-`, unique within the array; at most [MaxClientTools](DiGi.Harness.WebAPI.Constants.md#DiGi.Harness.WebAPI.Constants.Default.MaxClientTools 'DiGi\.Harness\.WebAPI\.Constants\.Default\.MaxClientTools') items.

```csharp
public static System.Collections.Generic.List<string>? ClientToolNames(this System.Text.Json.Nodes.JsonNode? jsonNode);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.ClientToolNames(thisSystem.Text.Json.Nodes.JsonNode).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The `ClientTools` value of the request body\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The names; empty when [jsonNode](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Query.ClientToolNames(thisSystem.Text.Json.Nodes.JsonNode).jsonNode 'DiGi\.Harness\.WebAPI\.Query\.ClientToolNames\(this System\.Text\.Json\.Nodes\.JsonNode\)\.jsonNode') is null; null when it is not a valid declaration \(the message answers 400\)\.

<a name='DiGi.Harness.WebAPI.Query.IsSessionFreshAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.DateTimeOffset,System.Threading.CancellationToken)'></a>

## Query\.IsSessionFreshAsync\(this HttpClient, Uri, string, DateTimeOffset, CancellationToken\) Method

Asks the user service when the user last entered their password, and says whether that is recent enough for a change that could spend their money\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> IsSessionFreshAsync(this System.Net.Http.HttpClient? httpClient, System.Uri? userWebAPIUri, string? token, System.DateTimeOffset now, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.IsSessionFreshAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.DateTimeOffset,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client\.

<a name='DiGi.Harness.WebAPI.Query.IsSessionFreshAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.DateTimeOffset,System.Threading.CancellationToken).userWebAPIUri'></a>

`userWebAPIUri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The base address of the user service\.

<a name='DiGi.Harness.WebAPI.Query.IsSessionFreshAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.DateTimeOffset,System.Threading.CancellationToken).token'></a>

`token` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user's session token\.

<a name='DiGi.Harness.WebAPI.Query.IsSessionFreshAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.DateTimeOffset,System.Threading.CancellationToken).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The moment to compare with\.

<a name='DiGi.Harness.WebAPI.Query.IsSessionFreshAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.DateTimeOffset,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the password was entered within [DiGi\.WebAPI\.Constants\.Session\.FreshMinutes](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.session.freshminutes 'DiGi\.WebAPI\.Constants\.Session\.FreshMinutes') \(a moment up to [ClockDifferenceSeconds](DiGi.Harness.WebAPI.Constants.md#DiGi.Harness.WebAPI.Constants.Default.ClockDifferenceSeconds 'DiGi\.Harness\.WebAPI\.Constants\.Default\.ClockDifferenceSeconds') ahead counts as now\), false when it was not, and null when the session could not be read\.

<a name='DiGi.Harness.WebAPI.Query.OwnModelsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,System.Threading.CancellationToken)'></a>

## Query\.OwnModelsAsync\(this HttpClient, Uri, string, IEnumerable\<UserProvider\>, CancellationToken\) Method

Reads the connections of a user as the chat lists them\. A model on a computer and one of a service no longer offered are listed as unusable with the reason; a model name with control characters or over [DiGi\.Harness\.Constants\.Default\.MaxModelNameCharacters](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.constants.default.maxmodelnamecharacters 'DiGi\.Harness\.Constants\.Default\.MaxModelNameCharacters') characters is left out\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Harness.WebAPI.Classes.OwnModel>?> OwnModelsAsync(this System.Net.Http.HttpClient? httpClient, System.Uri? userWebAPIUri, string? token, System.Collections.Generic.IEnumerable<DiGi.Harness.Classes.UserProvider>? userProviders, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.OwnModelsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client; it must not follow redirects\.

<a name='DiGi.Harness.WebAPI.Query.OwnModelsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,System.Threading.CancellationToken).userWebAPIUri'></a>

`userWebAPIUri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The base address of the user service\.

<a name='DiGi.Harness.WebAPI.Query.OwnModelsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,System.Threading.CancellationToken).token'></a>

`token` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user's session token\.

<a name='DiGi.Harness.WebAPI.Query.OwnModelsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,System.Threading.CancellationToken).userProviders'></a>

`userProviders` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Harness\.Classes\.UserProvider](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.userprovider 'DiGi\.Harness\.Classes\.UserProvider')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The services a user may connect\.

<a name='DiGi.Harness.WebAPI.Query.OwnModelsAsync(thisSystem.Net.Http.HttpClient,System.Uri,string,System.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OwnModel](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.OwnModel 'DiGi\.Harness\.WebAPI\.Classes\.OwnModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The connections, or null when the list could not be read\.

<a name='DiGi.Harness.WebAPI.Query.RequestCount(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,System.DateTimeOffset)'></a>

## Query\.RequestCount\(this RequestLimitStore, string, DateTimeOffset\) Method

Counts the requests of the last hour that [TryAddRequest\(this RequestLimitStore, string, int, DateTimeOffset, TimeSpan\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.TryAddRequest(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,int,System.DateTimeOffset,System.TimeSpan) 'DiGi\.Harness\.WebAPI\.Modify\.TryAddRequest\(this DiGi\.Harness\.WebAPI\.Classes\.RequestLimitStore, string, int, System\.DateTimeOffset, System\.TimeSpan\)') holds against a limit, without counting a new one\.

```csharp
public static int RequestCount(this DiGi.Harness.WebAPI.Classes.RequestLimitStore? requestLimitStore, string? key, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.RequestCount(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,System.DateTimeOffset).requestLimitStore'></a>

`requestLimitStore` [RequestLimitStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.RequestLimitStore 'DiGi\.Harness\.WebAPI\.Classes\.RequestLimitStore')

The counts\. This value can be null\.

<a name='DiGi.Harness.WebAPI.Query.RequestCount(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,System.DateTimeOffset).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The limit and the account\. This value can be null\.

<a name='DiGi.Harness.WebAPI.Query.RequestCount(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The moment the hour ends at\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The number of requests in the hour before [now](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Query.RequestCount(thisDiGi.Harness.WebAPI.Classes.RequestLimitStore,string,System.DateTimeOffset).now 'DiGi\.Harness\.WebAPI\.Query\.RequestCount\(this DiGi\.Harness\.WebAPI\.Classes\.RequestLimitStore, string, System\.DateTimeOffset\)\.now'); zero when nothing was counted\.

<a name='DiGi.Harness.WebAPI.Query.ServiceName(thisSystem.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,string)'></a>

## Query\.ServiceName\(this IEnumerable\<UserProvider\>, string\) Method

Names the service behind an address, so the chat can say where the operator's own model runs: the listed service with the same host\.

```csharp
public static string? ServiceName(this System.Collections.Generic.IEnumerable<DiGi.Harness.Classes.UserProvider>? userProviders, string? baseUri);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.ServiceName(thisSystem.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,string).userProviders'></a>

`userProviders` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Harness\.Classes\.UserProvider](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.userprovider 'DiGi\.Harness\.Classes\.UserProvider')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The services a user may connect\.

<a name='DiGi.Harness.WebAPI.Query.ServiceName(thisSystem.Collections.Generic.IEnumerable_DiGi.Harness.Classes.UserProvider_,string).baseUri'></a>

`baseUri` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The address of the model\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The service as shown to the user, or null when no listed service has that host\.

<a name='DiGi.Harness.WebAPI.Query.Transcript(thisDiGi.Harness.Classes.Conversation,DiGi.Harness.Enums.ThinkingVisibility)'></a>

## Query\.Transcript\(this Conversation, ThinkingVisibility\) Method

Builds the copy of a conversation sent to a client that reloads a session\.

Thinking follows the client's visibility: full text for [DiGi\.Harness\.Enums\.ThinkingVisibility\.Full](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility.full 'DiGi\.Harness\.Enums\.ThinkingVisibility\.Full'), one summary line for [DiGi\.Harness\.Enums\.ThinkingVisibility\.Summary](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility.summary 'DiGi\.Harness\.Enums\.ThinkingVisibility\.Summary') (and [DiGi\.Harness\.Enums\.ThinkingVisibility\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility.undefined 'DiGi\.Harness\.Enums\.ThinkingVisibility\.Undefined')), nothing for [DiGi\.Harness\.Enums\.ThinkingVisibility\.None](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility.none 'DiGi\.Harness\.Enums\.ThinkingVisibility\.None'). Signatures and redacted thinking data never leave the server. Text, tool calls and tool results are copied.

```csharp
public static DiGi.Harness.Classes.Conversation? Transcript(this DiGi.Harness.Classes.Conversation? conversation, DiGi.Harness.Enums.ThinkingVisibility thinkingVisibility);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.Transcript(thisDiGi.Harness.Classes.Conversation,DiGi.Harness.Enums.ThinkingVisibility).conversation'></a>

`conversation` [DiGi\.Harness\.Classes\.Conversation](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.conversation 'DiGi\.Harness\.Classes\.Conversation')

The conversation\.

<a name='DiGi.Harness.WebAPI.Query.Transcript(thisDiGi.Harness.Classes.Conversation,DiGi.Harness.Enums.ThinkingVisibility).thinkingVisibility'></a>

`thinkingVisibility` [DiGi\.Harness\.Enums\.ThinkingVisibility](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility 'DiGi\.Harness\.Enums\.ThinkingVisibility')

The client's thinking visibility\.

#### Returns
[DiGi\.Harness\.Classes\.Conversation](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.conversation 'DiGi\.Harness\.Classes\.Conversation')  
The filtered copy, or null when [conversation](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Query.Transcript(thisDiGi.Harness.Classes.Conversation,DiGi.Harness.Enums.ThinkingVisibility).conversation 'DiGi\.Harness\.WebAPI\.Query\.Transcript\(this DiGi\.Harness\.Classes\.Conversation, DiGi\.Harness\.Enums\.ThinkingVisibility\)\.conversation') is null\.

<a name='DiGi.Harness.WebAPI.Query.VisibleHarnessEvent(thisDiGi.Harness.Classes.HarnessEvent,DiGi.Harness.Enums.ThinkingVisibility)'></a>

## Query\.VisibleHarnessEvent\(this HarnessEvent, ThinkingVisibility\) Method

Filters one turn event by the client's thinking visibility, before it leaves the server\.

[DiGi\.Harness\.Enums\.ThinkingVisibility\.Full](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility.full 'DiGi\.Harness\.Enums\.ThinkingVisibility\.Full') passes thinking deltas and drops the completed-block event (the client already has the text). [DiGi\.Harness\.Enums\.ThinkingVisibility\.Summary](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility.summary 'DiGi\.Harness\.Enums\.ThinkingVisibility\.Summary') (also for [DiGi\.Harness\.Enums\.ThinkingVisibility\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility.undefined 'DiGi\.Harness\.Enums\.ThinkingVisibility\.Undefined')) drops the deltas and turns each completed block into one [DiGi\.Harness\.Classes\.ThinkingSummaryEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.thinkingsummaryevent 'DiGi\.Harness\.Classes\.ThinkingSummaryEvent') line. [DiGi\.Harness\.Enums\.ThinkingVisibility\.None](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility.none 'DiGi\.Harness\.Enums\.ThinkingVisibility\.None') drops all thinking. Every other event passes unchanged, [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') included: the page needs it to run the tool.

```csharp
public static DiGi.Harness.Classes.HarnessEvent? VisibleHarnessEvent(this DiGi.Harness.Classes.HarnessEvent? harnessEvent, DiGi.Harness.Enums.ThinkingVisibility thinkingVisibility);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Query.VisibleHarnessEvent(thisDiGi.Harness.Classes.HarnessEvent,DiGi.Harness.Enums.ThinkingVisibility).harnessEvent'></a>

`harnessEvent` [DiGi\.Harness\.Classes\.HarnessEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.harnessevent 'DiGi\.Harness\.Classes\.HarnessEvent')

The event\.

<a name='DiGi.Harness.WebAPI.Query.VisibleHarnessEvent(thisDiGi.Harness.Classes.HarnessEvent,DiGi.Harness.Enums.ThinkingVisibility).thinkingVisibility'></a>

`thinkingVisibility` [DiGi\.Harness\.Enums\.ThinkingVisibility](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility 'DiGi\.Harness\.Enums\.ThinkingVisibility')

The client's thinking visibility\.

#### Returns
[DiGi\.Harness\.Classes\.HarnessEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.harnessevent 'DiGi\.Harness\.Classes\.HarnessEvent')  
The event to send, or null to send nothing\.