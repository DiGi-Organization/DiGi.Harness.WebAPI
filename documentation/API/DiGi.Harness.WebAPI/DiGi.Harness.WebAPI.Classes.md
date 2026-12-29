#### [DiGi\.Harness\.WebAPI](DiGi.Harness.WebAPI.Overview.md 'DiGi\.Harness\.WebAPI\.Overview')

## DiGi\.Harness\.WebAPI\.Classes Namespace
### Classes

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits'></a>

## AssistantLimits Class

An account's limits of the assistant as they hold now, and what of them is used today\. A day is a day in UTC\.

```csharp
public class AssistantLimits : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AssistantLimits

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantLimits(long,long,long,long,DiGi.Harness.WebAPI.Classes.AssistantUsageCount,DiGi.Harness.WebAPI.Classes.AssistantUsageCount)'></a>

## AssistantLimits\(long, long, long, long, AssistantUsageCount, AssistantUsageCount\) Constructor

Initializes a new instance of the [AssistantLimits](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantLimits 'DiGi\.Harness\.WebAPI\.Classes\.AssistantLimits') class\.

```csharp
public AssistantLimits(long messagesPerHour, long messagesPerDay, long tokensPerDay, long ownMessagesPerDay, DiGi.Harness.WebAPI.Classes.AssistantUsageCount assistantUsageCount, DiGi.Harness.WebAPI.Classes.AssistantUsageCount assistantUsageCount_Own);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantLimits(long,long,long,long,DiGi.Harness.WebAPI.Classes.AssistantUsageCount,DiGi.Harness.WebAPI.Classes.AssistantUsageCount).messagesPerHour'></a>

`messagesPerHour` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

Messages per hour, whichever model answers\.

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantLimits(long,long,long,long,DiGi.Harness.WebAPI.Classes.AssistantUsageCount,DiGi.Harness.WebAPI.Classes.AssistantUsageCount).messagesPerDay'></a>

`messagesPerDay` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

Messages per day with the operator's models\.

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantLimits(long,long,long,long,DiGi.Harness.WebAPI.Classes.AssistantUsageCount,DiGi.Harness.WebAPI.Classes.AssistantUsageCount).tokensPerDay'></a>

`tokensPerDay` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

Tokens per day with the operator's models\.

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantLimits(long,long,long,long,DiGi.Harness.WebAPI.Classes.AssistantUsageCount,DiGi.Harness.WebAPI.Classes.AssistantUsageCount).ownMessagesPerDay'></a>

`ownMessagesPerDay` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

Messages per day with own models\.

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantLimits(long,long,long,long,DiGi.Harness.WebAPI.Classes.AssistantUsageCount,DiGi.Harness.WebAPI.Classes.AssistantUsageCount).assistantUsageCount'></a>

`assistantUsageCount` [AssistantUsageCount](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantUsageCount 'DiGi\.Harness\.WebAPI\.Classes\.AssistantUsageCount')

What the operator's models have used today\.

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantLimits(long,long,long,long,DiGi.Harness.WebAPI.Classes.AssistantUsageCount,DiGi.Harness.WebAPI.Classes.AssistantUsageCount).assistantUsageCount_Own'></a>

`assistantUsageCount_Own` [AssistantUsageCount](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantUsageCount 'DiGi\.Harness\.WebAPI\.Classes\.AssistantUsageCount')

What own models have used today\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantUsageCount'></a>

## AssistantLimits\.AssistantUsageCount Property

Gets what the operator's models have used today\.

```csharp
public DiGi.Harness.WebAPI.Classes.AssistantUsageCount AssistantUsageCount { get; }
```

#### Property Value
[AssistantUsageCount](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantUsageCount 'DiGi\.Harness\.WebAPI\.Classes\.AssistantUsageCount')

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.AssistantUsageCount_Own'></a>

## AssistantLimits\.AssistantUsageCount\_Own Property

Gets what own models have used today\.

```csharp
public DiGi.Harness.WebAPI.Classes.AssistantUsageCount AssistantUsageCount_Own { get; }
```

#### Property Value
[AssistantUsageCount](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantUsageCount 'DiGi\.Harness\.WebAPI\.Classes\.AssistantUsageCount')

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.MessagesPerDay'></a>

## AssistantLimits\.MessagesPerDay Property

Gets the messages per day with the operator's models\.

```csharp
public long MessagesPerDay { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.MessagesPerHour'></a>

## AssistantLimits\.MessagesPerHour Property

Gets the messages per hour, whichever model answers\.

```csharp
public long MessagesPerHour { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.OwnMessagesPerDay'></a>

## AssistantLimits\.OwnMessagesPerDay Property

Gets the messages per day with own models\.

```csharp
public long OwnMessagesPerDay { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Harness.WebAPI.Classes.AssistantLimits.TokensPerDay'></a>

## AssistantLimits\.TokensPerDay Property

Gets the tokens per day with the operator's models\.

```csharp
public long TokensPerDay { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Harness.WebAPI.Classes.AssistantUsageCount'></a>

## AssistantUsageCount Class

Today's messages and tokens of one account with one kind of model\.

```csharp
public class AssistantUsageCount : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AssistantUsageCount

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.AssistantUsageCount.AssistantUsageCount(long,long)'></a>

## AssistantUsageCount\(long, long\) Constructor

Initializes a new instance of the [AssistantUsageCount](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.AssistantUsageCount 'DiGi\.Harness\.WebAPI\.Classes\.AssistantUsageCount') class\.

```csharp
public AssistantUsageCount(long messages, long tokens);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.AssistantUsageCount.AssistantUsageCount(long,long).messages'></a>

`messages` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The messages counted today\.

<a name='DiGi.Harness.WebAPI.Classes.AssistantUsageCount.AssistantUsageCount(long,long).tokens'></a>

`tokens` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The tokens counted today\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.AssistantUsageCount.Messages'></a>

## AssistantUsageCount\.Messages Property

Gets the messages counted today\.

```csharp
public long Messages { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Harness.WebAPI.Classes.AssistantUsageCount.Tokens'></a>

## AssistantUsageCount\.Tokens Property

Gets the tokens counted today\.

```csharp
public long Tokens { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession'></a>

## ChatSession Class

One chat session: its owner, its conversation \(locked to one provider\) and the gate that lets one turn run at a time\.

```csharp
public class ChatSession : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ChatSession

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.ChatSession(string,string,DiGi.Harness.Classes.Conversation,System.DateTimeOffset)'></a>

## ChatSession\(string, string, Conversation, DateTimeOffset\) Constructor

Initializes a new instance of the [ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession') class\.

```csharp
public ChatSession(string id, string ownerId, DiGi.Harness.Classes.Conversation conversation, System.DateTimeOffset createdAt);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.ChatSession(string,string,DiGi.Harness.Classes.Conversation,System.DateTimeOffset).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session id\.

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.ChatSession(string,string,DiGi.Harness.Classes.Conversation,System.DateTimeOffset).ownerId'></a>

`ownerId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the user who owns the session\.

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.ChatSession(string,string,DiGi.Harness.Classes.Conversation,System.DateTimeOffset).conversation'></a>

`conversation` [DiGi\.Harness\.Classes\.Conversation](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.conversation 'DiGi\.Harness\.Classes\.Conversation')

The conversation, locked to one provider\.

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.ChatSession(string,string,DiGi.Harness.Classes.Conversation,System.DateTimeOffset).createdAt'></a>

`createdAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The creation time\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.ClientToolCallOutcomes'></a>

## ChatSession\.ClientToolCallOutcomes Property

Gets how the client tool calls of a step ended, keyed by tool\-use id, so the next client call of the same step can wait for its predecessor \([ClientTool](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool')\): true when it succeeded\.

An entry is added by whichever of the two calls comes first and removed by the successor.

```csharp
public System.Collections.Concurrent.ConcurrentDictionary<string,System.Threading.Tasks.TaskCompletionSource<bool>> ClientToolCallOutcomes { get; }
```

#### Property Value
[System\.Collections\.Concurrent\.ConcurrentDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')[System\.Threading\.Tasks\.TaskCompletionSource&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.ClientToolCalls'></a>

## ChatSession\.ClientToolCalls Property

Gets the client tool calls of the session keyed by tool\-use id: one entry per call a page was asked to run \([ClientTool](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool')\), completed by the page's answer \([Answer\(this ChatSession, ToolResultContent\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.Answer(thisDiGi.Harness.WebAPI.Classes.ChatSession,DiGi.Harness.Classes.ToolResultContent) 'DiGi\.Harness\.WebAPI\.Modify\.Answer\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSession, DiGi\.Harness\.Classes\.ToolResultContent\)')\)\.

An entry is added just before its [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') is sent. An answered call stays, so a second answer is told apart from an unknown id; a call that timed out, ended with the session or whose turn was cancelled is removed.

```csharp
public System.Collections.Concurrent.ConcurrentDictionary<string,System.Threading.Tasks.TaskCompletionSource<DiGi.Harness.Classes.ToolResultContent>> ClientToolCalls { get; }
```

#### Property Value
[System\.Collections\.Concurrent\.ConcurrentDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')[System\.Threading\.Tasks\.TaskCompletionSource&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')[DiGi\.Harness\.Classes\.ToolResultContent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.toolresultcontent 'DiGi\.Harness\.Classes\.ToolResultContent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.Closed'></a>

## ChatSession\.Closed Property

Gets the token source cancelled when the session leaves the store \([Close\(this ChatSession\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.Close(thisDiGi.Harness.WebAPI.Classes.ChatSession) 'DiGi\.Harness\.WebAPI\.Modify\.Close\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSession\)')\): deleted, evicted or expired\. Work that outlives a request, such as a client tool call waiting for the page, ends on it\.

```csharp
public System.Threading.CancellationTokenSource Closed { get; }
```

#### Property Value
[System\.Threading\.CancellationTokenSource](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokensource 'System\.Threading\.CancellationTokenSource')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.Conversation'></a>

## ChatSession\.Conversation Property

Gets the conversation, locked to one provider\.

```csharp
public DiGi.Harness.Classes.Conversation Conversation { get; }
```

#### Property Value
[DiGi\.Harness\.Classes\.Conversation](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.conversation 'DiGi\.Harness\.Classes\.Conversation')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.CreatedAt'></a>

## ChatSession\.CreatedAt Property

Gets the creation time\.

```csharp
public System.DateTimeOffset CreatedAt { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.Id'></a>

## ChatSession\.Id Property

Gets the session id\.

```csharp
public string Id { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.LastActivity'></a>

## ChatSession\.LastActivity Property

Gets or sets the time of the last request on the session; the idle timeout counts from it\.

```csharp
public System.DateTimeOffset LastActivity { get; set; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.OwnerId'></a>

## ChatSession\.OwnerId Property

Gets the id of the user who owns the session\.

```csharp
public string OwnerId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.ChatSession.SemaphoreSlim'></a>

## ChatSession\.SemaphoreSlim Property

Gets the gate that lets one turn run at a time; a second request while a turn runs answers 409\.

```csharp
public System.Threading.SemaphoreSlim SemaphoreSlim { get; }
```

#### Property Value
[System\.Threading\.SemaphoreSlim](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim 'System\.Threading\.SemaphoreSlim')

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore'></a>

## ChatSessionStore Class

The in\-memory chat sessions of a host, keyed by session id\.

Sessions are lost when the application restarts. Read and change them through [ChatSession\(this ChatSessionStore, string, string, DateTimeOffset\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Query.ChatSession(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string,System.DateTimeOffset) 'DiGi\.Harness\.WebAPI\.Query\.ChatSession\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore, string, string, System\.DateTimeOffset\)'), [Add\(this ChatSessionStore, ChatSession\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.Add(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Classes.ChatSession) 'DiGi\.Harness\.WebAPI\.Modify\.Add\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore, DiGi\.Harness\.WebAPI\.Classes\.ChatSession\)') and [Remove\(this ChatSessionStore, string, string\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.Remove(thisDiGi.Harness.WebAPI.Classes.ChatSessionStore,string,string) 'DiGi\.Harness\.WebAPI\.Modify\.Remove\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore, string, string\)'), which also drop expired sessions.

```csharp
public class ChatSessionStore : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ChatSessionStore

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore.ChatSessionStore(System.TimeSpan,int,System.Nullable_System.TimeSpan_)'></a>

## ChatSessionStore\(TimeSpan, int, Nullable\<TimeSpan\>\) Constructor

Initializes a new instance of the [ChatSessionStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore') class\.

```csharp
public ChatSessionStore(System.TimeSpan idleTimeout, int maxSessionsPerUser, System.Nullable<System.TimeSpan> clientToolTimeout=null);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore.ChatSessionStore(System.TimeSpan,int,System.Nullable_System.TimeSpan_).idleTimeout'></a>

`idleTimeout` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

How long a session lives without a request\.

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore.ChatSessionStore(System.TimeSpan,int,System.Nullable_System.TimeSpan_).maxSessionsPerUser'></a>

`maxSessionsPerUser` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many sessions one user may hold; creating one more removes that user's least recently used session\.

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore.ChatSessionStore(System.TimeSpan,int,System.Nullable_System.TimeSpan_).clientToolTimeout'></a>

`clientToolTimeout` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long a client tool call waits for the page's answer; null for [ClientToolTimeoutSeconds](DiGi.Harness.WebAPI.Constants.md#DiGi.Harness.WebAPI.Constants.Default.ClientToolTimeoutSeconds 'DiGi\.Harness\.WebAPI\.Constants\.Default\.ClientToolTimeoutSeconds')\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore.ChatSessions'></a>

## ChatSessionStore\.ChatSessions Property

Gets the sessions keyed by session id\.

```csharp
public System.Collections.Concurrent.ConcurrentDictionary<string,DiGi.Harness.WebAPI.Classes.ChatSession> ChatSessions { get; }
```

#### Property Value
[System\.Collections\.Concurrent\.ConcurrentDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')[ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore.ClientToolTimeout'></a>

## ChatSessionStore\.ClientToolTimeout Property

Gets how long a client tool call waits for the page's answer before the model gets an error result\.

```csharp
public System.TimeSpan ClientToolTimeout { get; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore.IdleTimeout'></a>

## ChatSessionStore\.IdleTimeout Property

Gets how long a session lives without a request\.

```csharp
public System.TimeSpan IdleTimeout { get; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Harness.WebAPI.Classes.ChatSessionStore.MaxSessionsPerUser'></a>

## ChatSessionStore\.MaxSessionsPerUser Property

Gets how many sessions one user may hold\.

```csharp
public int MaxSessionsPerUser { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Classes.ClientTool'></a>

## ClientTool Class

A tool that runs in the browser: the page declared its name with the message, the host supplied its definition \([IHarnessClientToolHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessClientToolHost')\), the model calls it, and the page answers\.

<b>Order.</b> The loop runs the calls of one step in parallel, but edits depend on order, so the client calls of a step go to the page one at a time in the model's order: a call finds its predecessor among the client calls of the last assistant message and waits until it has ended. After a failed client call the later ones of the step answer "Not run" without reaching the page: their input was planned on a state that no longer holds.

<b>One call.</b> It registers itself on the session ([ClientToolCalls](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession.ClientToolCalls 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession\.ClientToolCalls')), then emits [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') and starts its timeout. It ends in exactly one way: the page's answer (`sessions/{id}/toolresults`); an error result after [Timeout](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool.Timeout 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool\.Timeout'); an error result when the session closes ([Closed](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession.Closed 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession\.Closed')); or, when the turn is cancelled, the call is removed and the cancellation rethrown.

```csharp
public class ClientTool : DiGi.Harness.Interfaces.ITool, DiGi.Harness.Interfaces.IHarnessObject, DiGi.Core.Interfaces.IObject, DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ClientTool

Implements [DiGi\.Harness\.Interfaces\.ITool](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.interfaces.itool 'DiGi\.Harness\.Interfaces\.ITool'), [DiGi\.Harness\.Interfaces\.IHarnessObject](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.interfaces.iharnessobject 'DiGi\.Harness\.Interfaces\.IHarnessObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ClientTool(DiGi.Harness.Classes.ToolDefinition,DiGi.Harness.WebAPI.Classes.ChatSession,System.Collections.Generic.IEnumerable_string_,System.Func_DiGi.Harness.Classes.HarnessEvent,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.TimeSpan,System.TimeProvider)'></a>

## ClientTool\(ToolDefinition, ChatSession, IEnumerable\<string\>, Func\<HarnessEvent,CancellationToken,Task\>, TimeSpan, TimeProvider\) Constructor

Initializes a new instance of the [ClientTool](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool') class for one turn\.

```csharp
public ClientTool(DiGi.Harness.Classes.ToolDefinition toolDefinition, DiGi.Harness.WebAPI.Classes.ChatSession chatSession, System.Collections.Generic.IEnumerable<string> names, System.Func<DiGi.Harness.Classes.HarnessEvent,System.Threading.CancellationToken,System.Threading.Tasks.Task>? func, System.TimeSpan timeout, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ClientTool(DiGi.Harness.Classes.ToolDefinition,DiGi.Harness.WebAPI.Classes.ChatSession,System.Collections.Generic.IEnumerable_string_,System.Func_DiGi.Harness.Classes.HarnessEvent,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.TimeSpan,System.TimeProvider).toolDefinition'></a>

`toolDefinition` [DiGi\.Harness\.Classes\.ToolDefinition](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.tooldefinition 'DiGi\.Harness\.Classes\.ToolDefinition')

The host's definition of the tool\.

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ClientTool(DiGi.Harness.Classes.ToolDefinition,DiGi.Harness.WebAPI.Classes.ChatSession,System.Collections.Generic.IEnumerable_string_,System.Func_DiGi.Harness.Classes.HarnessEvent,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.TimeSpan,System.TimeProvider).chatSession'></a>

`chatSession` [ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession')

The session whose page answers the calls\.

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ClientTool(DiGi.Harness.Classes.ToolDefinition,DiGi.Harness.WebAPI.Classes.ChatSession,System.Collections.Generic.IEnumerable_string_,System.Func_DiGi.Harness.Classes.HarnessEvent,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.TimeSpan,System.TimeProvider).names'></a>

`names` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The names of every client tool of the turn, this one included: the calls ordered among each other\.

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ClientTool(DiGi.Harness.Classes.ToolDefinition,DiGi.Harness.WebAPI.Classes.ChatSession,System.Collections.Generic.IEnumerable_string_,System.Func_DiGi.Harness.Classes.HarnessEvent,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.TimeSpan,System.TimeProvider).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[DiGi\.Harness\.Classes\.HarnessEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.harnessevent 'DiGi\.Harness\.Classes\.HarnessEvent')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

The turn's event handler that streams [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') to the page, or null\.

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ClientTool(DiGi.Harness.Classes.ToolDefinition,DiGi.Harness.WebAPI.Classes.ChatSession,System.Collections.Generic.IEnumerable_string_,System.Func_DiGi.Harness.Classes.HarnessEvent,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.TimeSpan,System.TimeProvider).timeout'></a>

`timeout` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

How long a call waits for the page's answer once its event is sent\.

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ClientTool(DiGi.Harness.Classes.ToolDefinition,DiGi.Harness.WebAPI.Classes.ChatSession,System.Collections.Generic.IEnumerable_string_,System.Func_DiGi.Harness.Classes.HarnessEvent,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.TimeSpan,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the timeout and of the event's elapsed time; null for [System\.TimeProvider\.System](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider.system 'System\.TimeProvider\.System')\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ChatSession'></a>

## ClientTool\.ChatSession Property

Gets the session whose page answers the calls\.

```csharp
public DiGi.Harness.WebAPI.Classes.ChatSession ChatSession { get; }
```

#### Property Value
[ChatSession](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSession 'DiGi\.Harness\.WebAPI\.Classes\.ChatSession')

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.Timeout'></a>

## ClientTool\.Timeout Property

Gets how long a call waits for the page's answer once its event is sent\.

```csharp
public System.TimeSpan Timeout { get; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.TimeProvider'></a>

## ClientTool\.TimeProvider Property

Gets the clock of the timeout and of the event's elapsed time\.

```csharp
public System.TimeProvider TimeProvider { get; }
```

#### Property Value
[System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.ToolDefinition'></a>

## ClientTool\.ToolDefinition Property

Gets the definition sent to the model: the host's own\.

```csharp
public DiGi.Harness.Classes.ToolDefinition ToolDefinition { get; }
```

Implements [ToolDefinition](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.interfaces.itool.tooldefinition 'DiGi\.Harness\.Interfaces\.ITool\.ToolDefinition')

#### Property Value
[DiGi\.Harness\.Classes\.ToolDefinition](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.tooldefinition 'DiGi\.Harness\.Classes\.ToolDefinition')
### Methods

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.InvokeAsync(DiGi.Harness.Classes.ToolUseContent,System.Threading.CancellationToken)'></a>

## ClientTool\.InvokeAsync\(ToolUseContent, CancellationToken\) Method

Asks the page to run the tool, after the previous client call of the step has ended, and waits for its answer\.

```csharp
public System.Threading.Tasks.Task<DiGi.Harness.Classes.ToolResultContent> InvokeAsync(DiGi.Harness.Classes.ToolUseContent toolUseContent, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.InvokeAsync(DiGi.Harness.Classes.ToolUseContent,System.Threading.CancellationToken).toolUseContent'></a>

`toolUseContent` [DiGi\.Harness\.Classes\.ToolUseContent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.toolusecontent 'DiGi\.Harness\.Classes\.ToolUseContent')

The call made by the model, including its input\.

<a name='DiGi.Harness.WebAPI.Classes.ClientTool.InvokeAsync(DiGi.Harness.Classes.ToolUseContent,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the turn\.

Implements [InvokeAsync\(ToolUseContent, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.interfaces.itool.invokeasync#digi-harness-interfaces-itool-invokeasync(digi-harness-classes-toolusecontent-system-threading-cancellationtoken) 'DiGi\.Harness\.Interfaces\.ITool\.InvokeAsync\(DiGi\.Harness\.Classes\.ToolUseContent,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Harness\.Classes\.ToolResultContent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.toolresultcontent 'DiGi\.Harness\.Classes\.ToolResultContent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The page's answer \(its text and error flag\); an error result when the call has no id or the id is already waiting, an earlier client call of the step failed, the page did not answer within [Timeout](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool.Timeout 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool\.Timeout'), or the session closed\.

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent'></a>

## ClientToolCallEvent Class

The model called a client tool: the page runs it and posts the result to `sessions/{id}/toolresults` with the same [ToolUseId](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ToolUseId 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent\.ToolUseId')\.

Emitted by [ClientTool](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool') once the call is registered on the session (so an immediate answer is never 404) and, within a step, only after the previous client call has ended: between the [DiGi\.Harness\.Classes\.ToolCallStartedEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.toolcallstartedevent 'DiGi\.Harness\.Classes\.ToolCallStartedEvent') and the [DiGi\.Harness\.Classes\.ToolCallCompletedEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.toolcallcompletedevent 'DiGi\.Harness\.Classes\.ToolCallCompletedEvent') of the same call. The serialized type name (`_type`) is a wire contract of `harness-chat-core.js`.

```csharp
public class ClientToolCallEvent : DiGi.Harness.Classes.HarnessEvent, DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPISerializableObject, DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Harness\.Classes\.HarnessEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.harnessevent 'DiGi\.Harness\.Classes\.HarnessEvent') → ClientToolCallEvent

Implements [IHarnessWebAPISerializableObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPISerializableObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPISerializableObject'), [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(DiGi.Harness.WebAPI.Classes.ClientToolCallEvent)'></a>

## ClientToolCallEvent\(ClientToolCallEvent\) Constructor

Initializes a new instance of the [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') class by copying another instance\.

```csharp
public ClientToolCallEvent(DiGi.Harness.WebAPI.Classes.ClientToolCallEvent? clientToolCallEvent);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(DiGi.Harness.WebAPI.Classes.ClientToolCallEvent).clientToolCallEvent'></a>

`clientToolCallEvent` [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent')

The instance to copy from\.

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(string,string,string,double)'></a>

## ClientToolCallEvent\(string, string, string, double\) Constructor

Initializes a new instance of the [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') class\.

```csharp
public ClientToolCallEvent(string? toolUseId, string? name, string? inputJson, double elapsedMilliseconds);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(string,string,string,double).toolUseId'></a>

`toolUseId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The call identifier, echoed by the page's answer\.

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(string,string,string,double).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the client tool\.

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(string,string,string,double).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input as JSON text\.

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(string,string,string,double).elapsedMilliseconds'></a>

`elapsedMilliseconds` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The time elapsed since the turn started, in milliseconds\.

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(System.Text.Json.Nodes.JsonObject)'></a>

## ClientToolCallEvent\(JsonObject\) Constructor

Initializes a new instance of the [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') class from a JSON object\.

```csharp
public ClientToolCallEvent(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ClientToolCallEvent(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read from\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.InputJson'></a>

## ClientToolCallEvent\.InputJson Property

Gets the input as JSON text\.

```csharp
public string? InputJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.Name'></a>

## ClientToolCallEvent\.Name Property

Gets the name of the client tool\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.ClientToolCallEvent.ToolUseId'></a>

## ClientToolCallEvent\.ToolUseId Property

Gets the call identifier, echoed by the page's answer\.

```csharp
public string? ToolUseId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController'></a>

## HarnessChatController Class

The chat endpoints of the harness \(`harness/harnesschat`\): configuration, sessions, and one streamed turn per message\.

Every endpoint needs a signed-in user (resolved by the host's [IHarnessHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessHost')) and answers 401 otherwise; `configuration` instead answers `Enabled: false` so a client can hide its chat button. On a host without [IHarnessModelHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessModelHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessModelHost') the user must also be allowed by the configuration. A disabled harness or an unusable provider answers 503. Once a message stream has started its status cannot change, so later failures arrive as [DiGi\.Harness\.Classes\.ErrorEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.errorevent 'DiGi\.Harness\.Classes\.ErrorEvent')s followed by [DiGi\.Harness\.Classes\.TurnCompletedEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.turncompletedevent 'DiGi\.Harness\.Classes\.TurnCompletedEvent').

<b>Client tools.</b> A page may declare, by name, tools that run in the browser with each message (`ClientTools`). When the host implements [IHarnessClientToolHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessClientToolHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessClientToolHost'), it supplies its own definitions of the names it allows, and they are offered to the model as [ClientTool](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientTool 'DiGi\.Harness\.WebAPI\.Classes\.ClientTool')s: a call streams [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') and waits for the page's answer to `sessions/{id}/toolresults`, which never takes the session's turn lock.

<b>Own models.</b> When the host implements [IHarnessModelHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessModelHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessModelHost'), `services`, `models/available` and `models/{id}/test` serve the users' own connections. They take a signed-in user whatever the account's access to the chat, since they spend only the user's money.

<b>Who may chat, and how much.</b> On such a host the list of allowed users is not read. `configuration`, `sessions` and each message ask the user service for the account's access; DiGi's models need the access to all models. Each message also reads the account's limits, is counted before the first model call and has its tokens counted after each call; whatever cannot be read or counted refuses. A refusal answers `{ "Reason", "Message" }`. A session with a model `own:<id>` holds that id, never a key: the connection is opened for one turn, and no other model ever answers in its place.

```csharp
public class HarnessChatController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → HarnessChatController
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.HarnessChatController(DiGi.Harness.Classes.HarnessConfiguration,DiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Interfaces.IHarnessHost,System.Net.Http.IHttpClientFactory,System.TimeProvider,DiGi.Harness.WebAPI.Classes.RequestLimitStore)'></a>

## HarnessChatController\(HarnessConfiguration, ChatSessionStore, IHarnessHost, IHttpClientFactory, TimeProvider, RequestLimitStore\) Constructor

Initializes a new instance of the [HarnessChatController](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessChatController 'DiGi\.Harness\.WebAPI\.Classes\.HarnessChatController') class\.

```csharp
public HarnessChatController(DiGi.Harness.Classes.HarnessConfiguration harnessConfiguration, DiGi.Harness.WebAPI.Classes.ChatSessionStore chatSessionStore, DiGi.Harness.WebAPI.Interfaces.IHarnessHost harnessHost, System.Net.Http.IHttpClientFactory httpClientFactory, System.TimeProvider timeProvider, DiGi.Harness.WebAPI.Classes.RequestLimitStore requestLimitStore);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.HarnessChatController(DiGi.Harness.Classes.HarnessConfiguration,DiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Interfaces.IHarnessHost,System.Net.Http.IHttpClientFactory,System.TimeProvider,DiGi.Harness.WebAPI.Classes.RequestLimitStore).harnessConfiguration'></a>

`harnessConfiguration` [DiGi\.Harness\.Classes\.HarnessConfiguration](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.harnessconfiguration 'DiGi\.Harness\.Classes\.HarnessConfiguration')

The harness configuration\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.HarnessChatController(DiGi.Harness.Classes.HarnessConfiguration,DiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Interfaces.IHarnessHost,System.Net.Http.IHttpClientFactory,System.TimeProvider,DiGi.Harness.WebAPI.Classes.RequestLimitStore).chatSessionStore'></a>

`chatSessionStore` [ChatSessionStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ChatSessionStore 'DiGi\.Harness\.WebAPI\.Classes\.ChatSessionStore')

The session store\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.HarnessChatController(DiGi.Harness.Classes.HarnessConfiguration,DiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Interfaces.IHarnessHost,System.Net.Http.IHttpClientFactory,System.TimeProvider,DiGi.Harness.WebAPI.Classes.RequestLimitStore).harnessHost'></a>

`harnessHost` [IHarnessHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessHost')

The host's user, tool and prompt provider\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.HarnessChatController(DiGi.Harness.Classes.HarnessConfiguration,DiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Interfaces.IHarnessHost,System.Net.Http.IHttpClientFactory,System.TimeProvider,DiGi.Harness.WebAPI.Classes.RequestLimitStore).httpClientFactory'></a>

`httpClientFactory` [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory')

The factory of the HTTP client used for model requests\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.HarnessChatController(DiGi.Harness.Classes.HarnessConfiguration,DiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Interfaces.IHarnessHost,System.Net.Http.IHttpClientFactory,System.TimeProvider,DiGi.Harness.WebAPI.Classes.RequestLimitStore).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock for session activity and expiry\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.HarnessChatController(DiGi.Harness.Classes.HarnessConfiguration,DiGi.Harness.WebAPI.Classes.ChatSessionStore,DiGi.Harness.WebAPI.Interfaces.IHarnessHost,System.Net.Http.IHttpClientFactory,System.TimeProvider,DiGi.Harness.WebAPI.Classes.RequestLimitStore).requestLimitStore'></a>

`requestLimitStore` [RequestLimitStore](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.RequestLimitStore 'DiGi\.Harness\.WebAPI\.Classes\.RequestLimitStore')

The counts of the limited routes\.
### Methods

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.AvailableModelsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## HarnessChatController\.AvailableModelsAsync\(JsonObject, CancellationToken\) Method

Gets the models a key may use: a new key of a service, which is used for this one call and not kept, or the stored key of a connection\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> AvailableModelsAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.AvailableModelsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

Either `{ "provider", "key" }` or `{ "id" }`\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.AvailableModelsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
`{ "Models": [...] }`; 400, 401, 403 \(the session is not fresh, or the request is the assistant's\), 404, 409 \(the connection cannot be used\), 415, 422 \(the service refused the key\), 429 \(ten an hour\), 502 or 503\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ConfigurationAsync(System.Threading.CancellationToken)'></a>

## HarnessChatController\.ConfigurationAsync\(CancellationToken\) Method

Returns whether the chat is available to the signed\-in user, the selectable providers \(name, display name and model; where known its service, for an own model whether it is chat only and, when it cannot be used, why; never a URI or key\) and the thinking visibility options\. A host with limits per account \([IHarnessModelHost](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessModelHost 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessModelHost')\) also answers `HourMessages`, the messages the hourly limit of this site counts for the user now\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ConfigurationAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ConfigurationAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the configuration \(`Enabled: false` when the harness is off or the user is not allowed\); 401 when nobody is signed in; 503 when the user's own models could not be read\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.CreateSessionAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## HarnessChatController\.CreateSessionAsync\(JsonObject, CancellationToken\) Method

Starts a chat session with a provider; the session stays locked to it\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateSessionAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.CreateSessionAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The request body: `{"Provider": "name"}`; an empty name or body selects the default provider\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.CreateSessionAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with `{"Id", "ProviderName", "DisplayName"}`; 400 for an unknown provider; 401; 403 when the account may not use the assistant or this model; 409 for an own model that cannot be used; 410 for one that no longer exists; 415 when the request is not JSON; 503 when the harness is disabled, has no usable provider or the user service did not answer\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.DeleteSessionAsync(string,System.Threading.CancellationToken)'></a>

## HarnessChatController\.DeleteSessionAsync\(string, CancellationToken\) Method

Ends a session and drops its conversation\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DeleteSessionAsync(string? id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.DeleteSessionAsync(string,System.Threading.CancellationToken).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session id\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.DeleteSessionAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
204 when removed; 401; 404 for an unknown, foreign or expired session; 503 when the harness is disabled\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ExportAsync(string,string,System.Threading.CancellationToken)'></a>

## HarnessChatController\.ExportAsync\(string, string, CancellationToken\) Method

Exports a session as a JSON file download: a [DiGi\.Harness\.Classes\.ConversationExport](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.conversationexport 'DiGi\.Harness\.Classes\.ConversationExport') built by [DiGi\.Harness\.Create\.ConversationExport\(DiGi\.Harness\.Classes\.Conversation,DiGi\.Harness\.Enums\.ExportMode,System\.DateTimeOffset,System\.String\)](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.create.conversationexport#digi-harness-create-conversationexport(digi-harness-classes-conversation-digi-harness-enums-exportmode-system-datetimeoffset-system-string) 'DiGi\.Harness\.Create\.ConversationExport\(DiGi\.Harness\.Classes\.Conversation,DiGi\.Harness\.Enums\.ExportMode,System\.DateTimeOffset,System\.String\)')\.

`Messages` (the default) keeps the user and assistant text only; `Full` also keeps the complete thinking text whatever the client's thinking visibility, the tool calls and the tool results, so the file can be handed to a model for bug fixing. Signatures and redacted thinking data never leave the server. The response carries `Content-Disposition: attachment; filename="chat-<yyyyMMdd-HHmmss>-<messages|full>.json"` (UTC).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ExportAsync(string? id, string? mode=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ExportAsync(string,string,System.Threading.CancellationToken).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session id\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ExportAsync(string,string,System.Threading.CancellationToken).mode'></a>

`mode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The export mode by name: `Messages` \(default when omitted\) or `Full`, case\-insensitive\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ExportAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the export; 400 for an unknown mode; 401; 404 for an unknown, foreign or expired session; 409 while a turn of the session is running; 503 when the harness is disabled\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.MessageAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## HarnessChatController\.MessageAsync\(string, JsonObject, CancellationToken\) Method

Sends a user message and streams one turn of the agent loop as `text/event-stream`: one compact JSON event per `data:` line, the serialized type name in `_type`, ending with [DiGi\.Harness\.Classes\.TurnCompletedEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.turncompletedevent 'DiGi\.Harness\.Classes\.TurnCompletedEvent')\.

The categories of the harness are written through unchanged, so a client can tell the kinds of failure apart without knowing the provider's own answer: a key the provider refuses arrives as `ErrorEvent` with `ErrorCategory``KeyRefused` (an HTTP 401), a limit or credit used up as `LimitReached`, a request to wait as `TooManyRequests` (429), a request the provider refuses itself, such as a conversation too long for the model, as `RequestRefused` (400 and above), anything else upstream as `UpstreamFault` (500 and above) - and the `TurnCompletedEvent` that follows carries the same category in its `TurnResult`, which is the one the client reads at the end of a turn. An unexpected fault of this host is written as `HostFault` with both events, so the client does not blame the provider for it.

Thinking is filtered on the server by `ThinkingVisibility` ([VisibleHarnessEvent\(this HarnessEvent, ThinkingVisibility\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Query.VisibleHarnessEvent(thisDiGi.Harness.Classes.HarnessEvent,DiGi.Harness.Enums.ThinkingVisibility) 'DiGi\.Harness\.WebAPI\.Query\.VisibleHarnessEvent\(this DiGi\.Harness\.Classes\.HarnessEvent, DiGi\.Harness\.Enums\.ThinkingVisibility\)')), so `None` sends no thinking at all. Closing the connection cancels the turn. A comment line every few seconds keeps the stream open through proxies while a tool runs.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> MessageAsync(string? id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.MessageAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session id\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.MessageAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The request body: `{"Text": "...", "ThinkingVisibility": "Full" | "Summary" | "None", "ClientTools": ["name" | {"name", ...}]}`; `ClientTools` is optional and only its names are read \([ClientToolNames\(this JsonNode\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Query.ClientToolNames(thisSystem.Text.Json.Nodes.JsonNode) 'DiGi\.Harness\.WebAPI\.Query\.ClientToolNames\(this System\.Text\.Json\.Nodes\.JsonNode\)')\)\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.MessageAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the turn; ASP\.NET signals it when the client disconnects\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The event stream; before it starts: 400 for empty or too long text or an invalid `ClientTools` declaration, 401, 403 when the account may not use the assistant or this model, 404 for an unknown session, 409 when a turn of the session is already running or the own model cannot be used, 410 when the own model no longer exists, 415 when the request is not JSON, 429 at a limit, 503 when the harness is disabled, the session's provider is no longer usable or the account's access, limits or count could not be read\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ServicesAsync(System.Threading.CancellationToken)'></a>

## HarnessChatController\.ServicesAsync\(CancellationToken\) Method

Gets the cloud services a user may connect with a key of their own\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ServicesAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ServicesAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A JSON array with `Name`, `DisplayName` and `KeyUri` of every service; 401 without a user, 403 for the assistant, 404 when the host serves no own models, 503 when the harness is disabled\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.SessionAsync(string,System.Nullable_DiGi.Harness.Enums.ThinkingVisibility_,System.Threading.CancellationToken)'></a>

## HarnessChatController\.SessionAsync\(string, Nullable\<ThinkingVisibility\>, CancellationToken\) Method

Returns the transcript of a session, with thinking filtered by the requested visibility and no signatures\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SessionAsync(string? id, System.Nullable<DiGi.Harness.Enums.ThinkingVisibility> thinkingVisibility=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.SessionAsync(string,System.Nullable_DiGi.Harness.Enums.ThinkingVisibility_,System.Threading.CancellationToken).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session id\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.SessionAsync(string,System.Nullable_DiGi.Harness.Enums.ThinkingVisibility_,System.Threading.CancellationToken).thinkingVisibility'></a>

`thinkingVisibility` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Harness\.Enums\.ThinkingVisibility](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.enums.thinkingvisibility 'DiGi\.Harness\.Enums\.ThinkingVisibility')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The thinking visibility: `Full`, `Summary` \(default\) or `None`\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.SessionAsync(string,System.Nullable_DiGi.Harness.Enums.ThinkingVisibility_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the conversation; 401; 404 for an unknown, foreign or expired session; 503 when the harness is disabled\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.TestModelAsync(System.Guid,System.Threading.CancellationToken)'></a>

## HarnessChatController\.TestModelAsync\(Guid, CancellationToken\) Method

Tests one of the user's connections with one call that carries the assistant's real instructions and tool descriptions, stores the result with the user service and answers it\.

The test ends after [ModelTestTimeoutSeconds](DiGi.Harness.WebAPI.Constants.md#DiGi.Harness.WebAPI.Constants.Default.ModelTestTimeoutSeconds 'DiGi\.Harness\.WebAPI\.Constants\.Default\.ModelTestTimeoutSeconds') seconds, or when the request is cancelled. While it runs, a space is sent every [KeepAliveSeconds](DiGi.Harness.WebAPI.Constants.md#DiGi.Harness.WebAPI.Constants.Default.KeepAliveSeconds 'DiGi\.Harness\.WebAPI\.Constants\.Default\.KeepAliveSeconds') seconds ahead of the JSON, so a proxy does not give up on a silent answer.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> TestModelAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.TestModelAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The connection\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.TestModelAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
`{ "TestResult": n }` with the numbers of `UserModelTestResult`; 401, 403, 404, 409 \(the connection cannot be used\), 415, 429 \(ten an hour\) or 503 \(the test could not tell: the service's limit\)\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ToolResultAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## HarnessChatController\.ToolResultAsync\(string, JsonObject, CancellationToken\) Method

Answers a client tool call: the page posts the result of a tool it ran after a [ClientToolCallEvent](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.ClientToolCallEvent 'DiGi\.Harness\.WebAPI\.Classes\.ClientToolCallEvent') of the session's running turn, and the model gets it as the tool result\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ToolResultAsync(string? id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ToolResultAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session id\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ToolResultAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The request body: `{"ToolUseId": "...", "Content": "text" | any JSON, "IsError": false}`; JSON content other than a string is passed on as JSON text; `IsError` defaults to false\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessChatController.ToolResultAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
204 when the waiting call took the answer; 400 without a `ToolUseId` or with an `IsError` that is not a boolean; 401; 404 for an unknown, foreign or expired session, or a tool\-use id that is not waiting \(unknown, timed out or cancelled\); 409 when the call has already been answered; 413 for a body above [MaxToolResultRequestBytes](DiGi.Harness.WebAPI.Constants.md#DiGi.Harness.WebAPI.Constants.Default.MaxToolResultRequestBytes 'DiGi\.Harness\.WebAPI\.Constants\.Default\.MaxToolResultRequestBytes'); 415 when the request is not JSON; 503 when the harness is disabled\. It never takes the session's turn lock, which the waiting turn holds\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessUser'></a>

## HarnessUser Class

The signed\-in user of a chat request, as resolved by the host\.

```csharp
public class HarnessUser : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → HarnessUser

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.HarnessUser.HarnessUser(string,string,string)'></a>

## HarnessUser\(string, string, string\) Constructor

Initializes a new instance of the [HarnessUser](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.HarnessUser 'DiGi\.Harness\.WebAPI\.Classes\.HarnessUser') class\.

```csharp
public HarnessUser(string id, string? displayName, string? credential);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.HarnessUser.HarnessUser(string,string,string).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The stable user id; sessions are owned by it\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessUser.HarnessUser(string,string,string).displayName'></a>

`displayName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name shown to the user, or null\.

<a name='DiGi.Harness.WebAPI.Classes.HarnessUser.HarnessUser(string,string,string).credential'></a>

`credential` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The credential the host's tools act with \(for example the user's bearer token\), or null; never logged or returned to a client\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.HarnessUser.Credential'></a>

## HarnessUser\.Credential Property

Gets the credential the host's tools act with, or null; never logged or returned to a client\.

```csharp
public string? Credential { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.HarnessUser.DisplayName'></a>

## HarnessUser\.DisplayName Property

Gets the name shown to the user, or null\.

```csharp
public string? DisplayName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.HarnessUser.Id'></a>

## HarnessUser\.Id Property

Gets the stable user id; sessions are owned by it\.

```csharp
public string Id { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.OwnModel'></a>

## OwnModel Class

One of a user's connections as the chat lists it: a model at a cloud service, or one that cannot be used with the reason\. It holds no key\.

```csharp
public class OwnModel : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OwnModel

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string)'></a>

## OwnModel\(Guid, string, string, string, bool, bool, Nullable\<Guid\>, string\) Constructor

Initializes a new instance of the [OwnModel](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.OwnModel 'DiGi\.Harness\.WebAPI\.Classes\.OwnModel') class\.

```csharp
public OwnModel(System.Guid id, string name, string model, string service, bool isDefault, bool isChatOnly, System.Nullable<System.Guid> nodeId=null, string? unusableMessage=null);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The connection\.

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the user gave it\.

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string).model'></a>

`model` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The model's name at the service\.

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string).service'></a>

`service` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The service, as shown to the user\.

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it is the account's default model\.

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string).isChatOnly'></a>

`isChatOnly` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether its test showed that it cannot use tools\.

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine of a model on a computer, or null for a cloud service\.

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.OwnModel(System.Guid,string,string,string,bool,bool,System.Nullable_System.Guid_,string).unusableMessage'></a>

`unusableMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the chat cannot use it, or null when it can\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.Id'></a>

## OwnModel\.Id Property

Gets the connection\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.IsChatOnly'></a>

## OwnModel\.IsChatOnly Property

Gets a value indicating whether its test showed that it cannot use tools\.

```csharp
public bool IsChatOnly { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.IsDefault'></a>

## OwnModel\.IsDefault Property

Gets a value indicating whether it is the account's default model\.

```csharp
public bool IsDefault { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.Model'></a>

## OwnModel\.Model Property

Gets the model's name at the service\.

```csharp
public string Model { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.Name'></a>

## OwnModel\.Name Property

Gets the name the user gave the connection\.

```csharp
public string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.NodeId'></a>

## OwnModel\.NodeId Property

Gets the machine of a model on a computer, or null for a cloud service\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.Service'></a>

## OwnModel\.Service Property

Gets the service, as shown to the user\.

```csharp
public string Service { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.OwnModel.UnusableMessage'></a>

## OwnModel\.UnusableMessage Property

Gets why the chat cannot use it, or null when it can\.

```csharp
public string? UnusableMessage { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.RequestLimitStore'></a>

## RequestLimitStore Class

When each account last used a limited route\. Kept in memory, per site: a restart forgets it, and two sites count apart\.

```csharp
public class RequestLimitStore : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → RequestLimitStore

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Properties

<a name='DiGi.Harness.WebAPI.Classes.RequestLimitStore.Requests'></a>

## RequestLimitStore\.Requests Property

Gets the moments of the requests still counted, by the name of the limit and the account\.

```csharp
public System.Collections.Concurrent.ConcurrentDictionary<string,System.Collections.Generic.Queue<System.DateTimeOffset>> Requests { get; }
```

#### Property Value
[System\.Collections\.Concurrent\.ConcurrentDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')[System\.Collections\.Generic\.Queue&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.queue-1 'System\.Collections\.Generic\.Queue\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.queue-1 'System\.Collections\.Generic\.Queue\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2 'System\.Collections\.Concurrent\.ConcurrentDictionary\`2')

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult'></a>

## UserModelProviderResult Class

A user's connection opened for one use, or why it could not be\.

The provider holds the user's key: keep it for that use only, and never log or serialize it.

```csharp
public class UserModelProviderResult : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.IResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelProviderResult

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.UserModelProviderResult(DiGi.Harness.Classes.ProviderConfiguration,int,string,string,bool)'></a>

## UserModelProviderResult\(ProviderConfiguration, int, string, string, bool\) Constructor

Initializes a new instance of the [UserModelProviderResult](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.UserModelProviderResult 'DiGi\.Harness\.WebAPI\.Classes\.UserModelProviderResult') class\.

```csharp
public UserModelProviderResult(DiGi.Harness.Classes.ProviderConfiguration? providerConfiguration, int statusCode, string? reason, string? message, bool isChatOnly=false);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.UserModelProviderResult(DiGi.Harness.Classes.ProviderConfiguration,int,string,string,bool).providerConfiguration'></a>

`providerConfiguration` [DiGi\.Harness\.Classes\.ProviderConfiguration](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.providerconfiguration 'DiGi\.Harness\.Classes\.ProviderConfiguration')

The provider, or null when the connection cannot be used\.

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.UserModelProviderResult(DiGi.Harness.Classes.ProviderConfiguration,int,string,string,bool).statusCode'></a>

`statusCode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The HTTP status to answer with: 200, 401, 404, 409 or 503\.

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.UserModelProviderResult(DiGi.Harness.Classes.ProviderConfiguration,int,string,string,bool).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A word for why the connection cannot be used, or null\.

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.UserModelProviderResult(DiGi.Harness.Classes.ProviderConfiguration,int,string,string,bool).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The same for a person, or null\.

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.UserModelProviderResult(DiGi.Harness.Classes.ProviderConfiguration,int,string,string,bool).isChatOnly'></a>

`isChatOnly` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the connection cannot use tools\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.IsChatOnly'></a>

## UserModelProviderResult\.IsChatOnly Property

Gets a value indicating whether the connection's test showed that it cannot use tools\.

```csharp
public bool IsChatOnly { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.Message'></a>

## UserModelProviderResult\.Message Property

Gets why the connection cannot be used, for a person\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.ProviderConfiguration'></a>

## UserModelProviderResult\.ProviderConfiguration Property

Gets the provider, or null when the connection cannot be used\.

```csharp
public DiGi.Harness.Classes.ProviderConfiguration? ProviderConfiguration { get; }
```

#### Property Value
[DiGi\.Harness\.Classes\.ProviderConfiguration](https://learn.microsoft.com/en-us/dotnet/api/digi.harness.classes.providerconfiguration 'DiGi\.Harness\.Classes\.ProviderConfiguration')

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.Reason'></a>

## UserModelProviderResult\.Reason Property

Gets a word for why the connection cannot be used\.

```csharp
public string? Reason { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Classes.UserModelProviderResult.StatusCode'></a>

## UserModelProviderResult\.StatusCode Property

Gets the HTTP status to answer with\.

```csharp
public int StatusCode { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Classes.UserWebAPIResult'></a>

## UserWebAPIResult Class

The answer of the user service to one request\.

```csharp
public class UserWebAPIResult : DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.IResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserWebAPIResult

Implements [IHarnessWebAPIObject](DiGi.Harness.WebAPI.Interfaces.md#DiGi.Harness.WebAPI.Interfaces.IHarnessWebAPIObject 'DiGi\.Harness\.WebAPI\.Interfaces\.IHarnessWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.IResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iresult 'DiGi\.Core\.Interfaces\.IResult')
### Constructors

<a name='DiGi.Harness.WebAPI.Classes.UserWebAPIResult.UserWebAPIResult(int,System.Text.Json.Nodes.JsonNode)'></a>

## UserWebAPIResult\(int, JsonNode\) Constructor

Initializes a new instance of the [UserWebAPIResult](DiGi.Harness.WebAPI.Classes.md#DiGi.Harness.WebAPI.Classes.UserWebAPIResult 'DiGi\.Harness\.WebAPI\.Classes\.UserWebAPIResult') class\.

```csharp
public UserWebAPIResult(int statusCode, System.Text.Json.Nodes.JsonNode? jsonNode);
```
#### Parameters

<a name='DiGi.Harness.WebAPI.Classes.UserWebAPIResult.UserWebAPIResult(int,System.Text.Json.Nodes.JsonNode).statusCode'></a>

`statusCode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The HTTP status, or 0 when there was no answer\.

<a name='DiGi.Harness.WebAPI.Classes.UserWebAPIResult.UserWebAPIResult(int,System.Text.Json.Nodes.JsonNode).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The body of a successful answer, or null\.
### Properties

<a name='DiGi.Harness.WebAPI.Classes.UserWebAPIResult.JsonNode'></a>

## UserWebAPIResult\.JsonNode Property

Gets the body of a successful answer, or null\.

```csharp
public System.Text.Json.Nodes.JsonNode? JsonNode { get; }
```

#### Property Value
[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

<a name='DiGi.Harness.WebAPI.Classes.UserWebAPIResult.StatusCode'></a>

## UserWebAPIResult\.StatusCode Property

Gets the HTTP status, or 0 when there was no answer\.

```csharp
public int StatusCode { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')