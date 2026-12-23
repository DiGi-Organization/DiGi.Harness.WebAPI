#### [DiGi\.Harness\.WebAPI](DiGi.Harness.WebAPI.Overview.md 'DiGi\.Harness\.WebAPI\.Overview')

## DiGi\.Harness\.WebAPI\.Constants Namespace
### Classes

<a name='DiGi.Harness.WebAPI.Constants.AssistantSettingKey'></a>

## AssistantSettingKey Class

The keys of the assistant's limits in the settings of the user service\.

```csharp
public static class AssistantSettingKey
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AssistantSettingKey
### Fields

<a name='DiGi.Harness.WebAPI.Constants.AssistantSettingKey.MessagesPerDay'></a>

## AssistantSettingKey\.MessagesPerDay Field

Messages per day with the operator's models\.

```csharp
public const string MessagesPerDay = "assistant.messagesPerDay";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Constants.AssistantSettingKey.MessagesPerHour'></a>

## AssistantSettingKey\.MessagesPerHour Field

Messages per hour, whichever model answers\.

```csharp
public const string MessagesPerHour = "assistant.messagesPerHour";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Constants.AssistantSettingKey.OwnMessagesPerDay'></a>

## AssistantSettingKey\.OwnMessagesPerDay Field

Messages per day with the user's own models\.

```csharp
public const string OwnMessagesPerDay = "assistant.ownMessagesPerDay";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Constants.AssistantSettingKey.TokensPerDay'></a>

## AssistantSettingKey\.TokensPerDay Field

Tokens per day with the operator's models\.

```csharp
public const string TokensPerDay = "assistant.tokensPerDay";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Constants.Default'></a>

## Default Class

Defaults of the harness web layer\.

```csharp
public static class Default
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Default
### Fields

<a name='DiGi.Harness.WebAPI.Constants.Default.ClientToolTimeoutSeconds'></a>

## Default\.ClientToolTimeoutSeconds Field

How long a client tool call waits for the page's answer, in seconds\.

```csharp
public const int ClientToolTimeoutSeconds = 120;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.ClockDifferenceSeconds'></a>

## Default\.ClockDifferenceSeconds Field

How far the clock of the user service may be ahead of this server's when the age of a sign\-in is checked, in seconds\.

```csharp
public const int ClockDifferenceSeconds = 120;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.HttpClientName'></a>

## Default\.HttpClientName Field

The name of the [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory') client used for model requests\.

```csharp
public const string HttpClientName = "DiGi.Harness";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Constants.Default.KeepAliveSeconds'></a>

## Default\.KeepAliveSeconds Field

How often a comment line keeps an idle event stream open through proxies, in seconds\.

```csharp
public const int KeepAliveSeconds = 15;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.KeyHintCharacters'></a>

## Default\.KeyHintCharacters Field

The last characters of a key that are kept readable beside the sealed key, as the settings card does\.

```csharp
public const int KeyHintCharacters = 4;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxClientToolNameCharacters'></a>

## Default\.MaxClientToolNameCharacters Field

The maximum length of a client tool name, in characters \(the model providers' limit\)\.

```csharp
public const int MaxClientToolNameCharacters = 64;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxClientTools'></a>

## Default\.MaxClientTools Field

The maximum number of client tools a page may declare with one message\.

```csharp
public const int MaxClientTools = 64;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxKeyCharacters'></a>

## Default\.MaxKeyCharacters Field

The longest key of a service that is accepted\.

```csharp
public const int MaxKeyCharacters = 4096;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxMessageCharacters'></a>

## Default\.MaxMessageCharacters Field

The maximum length of one user message, in characters\.

```csharp
public const int MaxMessageCharacters = 8000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxOwnModelNameCharacters'></a>

## Default\.MaxOwnModelNameCharacters Field

The most characters of a connection's name the chat shows\.

```csharp
public const int MaxOwnModelNameCharacters = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxSessionsPerUser'></a>

## Default\.MaxSessionsPerUser Field

How many chat sessions one user may hold\.

```csharp
public const int MaxSessionsPerUser = 5;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxThinkingSummaryCharacters'></a>

## Default\.MaxThinkingSummaryCharacters Field

The maximum length of a thinking summary line, in characters\.

```csharp
public const int MaxThinkingSummaryCharacters = 200;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxToolResultRequestBytes'></a>

## Default\.MaxToolResultRequestBytes Field

The maximum size of a page's answer to a client tool call \(`toolresults`\), in bytes: a few times the default result cap of 20 000 characters; a larger body answers 413\.

```csharp
public const int MaxToolResultRequestBytes = 262144;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxUserModelRequestBytes'></a>

## Default\.MaxUserModelRequestBytes Field

The maximum size of a request body about a user's model, in bytes\.

```csharp
public const int MaxUserModelRequestBytes = 16384;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxUserModelRequestsPerHour'></a>

## Default\.MaxUserModelRequestsPerHour Field

The most model listings, and the most model tests, one account may ask for in an hour, each counted on its own\.

```csharp
public const int MaxUserModelRequestsPerHour = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.MaxUserWebAPIResponseBytes'></a>

## Default\.MaxUserWebAPIResponseBytes Field

The maximum number of bytes read of an answer of the user service: 1 Mi\.

```csharp
public const int MaxUserWebAPIResponseBytes = 1048576;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.ModelTestTimeoutSeconds'></a>

## Default\.ModelTestTimeoutSeconds Field

How long the test of a model may take, in seconds\.

```csharp
public const int ModelTestTimeoutSeconds = 120;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.OwnModelPrefix'></a>

## Default\.OwnModelPrefix Field

What the name of a provider made of a user's own connection starts with; the connection's identifier follows\.

```csharp
public const string OwnModelPrefix = "own:";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Constants.Default.SessionIdleTimeoutMinutes'></a>

## Default\.SessionIdleTimeoutMinutes Field

How long a chat session lives without a request, in minutes\.

```csharp
public const int SessionIdleTimeoutMinutes = 120;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.WebAPI.Constants.Default.SubjectHeaderName'></a>

## Default\.SubjectHeaderName Field

The header that says a request comes from the assistant\. A request carrying it may not use a user's own models\.

```csharp
public const string SubjectHeaderName = "X-DiGi-Subject";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.WebAPI.Constants.Default.UserWebAPITimeoutSeconds'></a>

## Default\.UserWebAPITimeoutSeconds Field

How long one request to the user service may take, in seconds\.

```csharp
public const int UserWebAPITimeoutSeconds = 30;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')