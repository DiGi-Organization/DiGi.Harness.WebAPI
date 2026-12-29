#### [DiGi\.Harness\.WebAPI](DiGi.Harness.WebAPI.Overview.md 'DiGi\.Harness\.WebAPI\.Overview')

## DiGi\.Harness\.WebAPI\.Interfaces Namespace
### Interfaces

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost'></a>

## IHarnessClientToolHost Interface

What a web host provides when its pages may offer client tools: tools that run in the browser, so the model can act on state only the page holds\.

The page declares tools by name with each message (`ClientTools`); the host answers with <b>its own</b> definitions for the names it allows, so no text written by the page reaches the model's tool list. The host implements this on the same class as its [IHarnessHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessHost'). A host that does not implement it gets no client tools: the declared names are ignored. Each definition becomes a [ClientTool](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool') for that turn; a name that collides with a server tool, or that the page did not declare, is dropped by the controller.

```csharp
public interface IHarnessClientToolHost : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Methods

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost.ClientToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Collections.Generic.IReadOnlyList_string_,System.Threading.CancellationToken)'></a>

## IHarnessClientToolHost\.ClientToolsAsync\(HttpContext, HarnessUser, IReadOnlyList\<string\>, CancellationToken\) Method

Returns the host's own definitions of the client tools a page declared, for one turn of a user's request\.

A capability allowlist decides who gets client tools at all; unlike `Harness.json``AllowedUserIds`, an empty list means nobody.

```csharp
System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<DiGi.Harness.Classes.ToolDefinition>> ClientToolsAsync(Microsoft.AspNetCore.Http.HttpContext httpContext, DiGi.Harness.WebAPI.Classes.HarnessUser harnessUser, System.Collections.Generic.IReadOnlyList<string> names, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost.ClientToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Collections.Generic.IReadOnlyList_string_,System.Threading.CancellationToken).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost.ClientToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Collections.Generic.IReadOnlyList_string_,System.Threading.CancellationToken).harnessUser'></a>

`harnessUser` [HarnessUser](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser')

The signed\-in user\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost.ClientToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Collections.Generic.IReadOnlyList_string_,System.Threading.CancellationToken).names'></a>

`names` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The tool names the page declared, already checked \(unique, at most [MaxClientTools](DiGi.Harness.WebAPI.Constants.md#DiGi.Harness.WebAPI.Constants.Default.MaxClientTools 'DiGi\.Harness\.WebAPI\.Constants\.Default\.MaxClientTools'), letters, digits, `_` and `-`\)\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost.ClientToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Collections.Generic.IReadOnlyList_string_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Harness\.Classes\.ToolDefinition](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.tooldefinition 'DiGi\.Harness\.Classes\.ToolDefinition')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The host's definitions of the declared names it allows for this user; empty to offer none\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost'></a>

## IHarnessHost Interface

What a web host provides to the harness: who the user is, which tools that user gets, and the system prompt\.

Everything project-specific lives behind this interface, in the host (for example `GISHarnessHost` in DiGi.GIS.WebAPI.UI); DiGi.Harness.WebAPI holds none of it. The host registers its implementation as a singleton after calling [InitializeAsync\(this IServiceCollection\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection) 'DiGi\.Harness\.WebAPI\.Modify\.InitializeAsync\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)').

```csharp
public interface IHarnessHost : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Methods

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.SystemPromptAsync(System.Threading.CancellationToken)'></a>

## IHarnessHost\.SystemPromptAsync\(CancellationToken\) Method

Builds the system prompt sent with every request of a turn\.

Keep it stable between turns: it is the cached prefix of every Anthropic request.

```csharp
System.Threading.Tasks.Task<string?> SystemPromptAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.SystemPromptAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the build\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The system prompt, or null for none\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.ToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Threading.CancellationToken)'></a>

## IHarnessHost\.ToolsAsync\(HttpContext, HarnessUser, CancellationToken\) Method

Creates the tools offered to the model for one turn of a user's request, bound to that user's credentials\.

```csharp
System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<DiGi.Harness.Interfaces.ITool>> ToolsAsync(Microsoft.AspNetCore.Http.HttpContext httpContext, DiGi.Harness.WebAPI.Classes.HarnessUser harnessUser, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.ToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Threading.CancellationToken).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.ToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Threading.CancellationToken).harnessUser'></a>

`harnessUser` [HarnessUser](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser')

The signed\-in user\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.ToolsAsync(Microsoft.AspNetCore.Http.HttpContext,DiGi.Harness.WebAPI.Classes.HarnessUser,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the setup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Harness\.Interfaces\.ITool](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.interfaces.itool 'DiGi\.Harness\.Interfaces\.ITool')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The tools; empty for a plain chat\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.UserAsync(Microsoft.AspNetCore.Http.HttpContext,System.Threading.CancellationToken)'></a>

## IHarnessHost\.UserAsync\(HttpContext, CancellationToken\) Method

Resolves the signed\-in user of a request\.

```csharp
System.Threading.Tasks.Task<DiGi.Harness.WebAPI.Classes.HarnessUser?> UserAsync(Microsoft.AspNetCore.Http.HttpContext httpContext, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.UserAsync(Microsoft.AspNetCore.Http.HttpContext,System.Threading.CancellationToken).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessHost.UserAsync(Microsoft.AspNetCore.Http.HttpContext,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[HarnessUser](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The user, or null when the request is not signed in; the chat endpoints then answer 401\.

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessModelHost'></a>

## IHarnessModelHost Interface

A host that lets users connect models of their own\. Implement it next to [IHarnessHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessHost'); a host without it serves none of the routes about them\.

The [Id](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser.Id 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser\.Id') of the host must be the account's e-mail address as the user service knows it, since a stored key opens only for the same account, and [Credential](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser.Credential 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser\.Credential') the user's session token.

```csharp
public interface IHarnessModelHost : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Properties

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessModelHost.UserWebAPIUri'></a>

## IHarnessModelHost\.UserWebAPIUri Property

Gets the base address of the user service, which holds the users' connections\.

```csharp
System.Uri UserWebAPIUri { get; }
```

#### Property Value
[System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject'></a>

## IHarnessWebAPIObject Interface

Marker interface for all objects belonging to the DiGi\.Harness\.WebAPI project\.

```csharp
public interface IHarnessWebAPIObject : DiGi.Core.Interfaces.IObject
```

Derived  
↳ [AssistantLimits](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantLimits 'DiGi\.Harness\.WebAPI\.Classes\.AssistantLimits')  
↳ [AssistantUsageCount](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantUsageCount 'DiGi\.Harness\.WebAPI\.Classes\.AssistantUsageCount')  
↳ [ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession')  
↳ [ChatSessionStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore')  
↳ [ClientTool](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool')  
↳ [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent')  
↳ [HarnessUser](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser')  
↳ [OwnModel](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.OwnModel 'DiGi\.Harness\.WebAPI\.Classes\.OwnModel')  
↳ [RequestLimitStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.RequestLimitStore 'DiGi\.Harness\.WebAPI\.Classes\.RequestLimitStore')  
↳ [UserModelProviderResult](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.UserModelProviderResult 'DiGi\.Harness\.WebAPI\.Classes\.UserModelProviderResult')  
↳ [UserWebAPIResult](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.UserWebAPIResult 'DiGi\.Harness\.WebAPI\.Classes\.UserWebAPIResult')  
↳ [IHarnessClientToolHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessClientToolHost')  
↳ [IHarnessHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessHost')  
↳ [IHarnessModelHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessModelHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessModelHost')  
↳ [IHarnessWebAPISerializableObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPISerializableObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPISerializableObject')

Implements [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')

<a name='DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPISerializableObject'></a>

## IHarnessWebAPISerializableObject Interface

Marker interface for all serializable objects belonging to the DiGi\.Harness\.WebAPI project\.

```csharp
public interface IHarnessWebAPISerializableObject : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Derived  
↳ [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent')

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')