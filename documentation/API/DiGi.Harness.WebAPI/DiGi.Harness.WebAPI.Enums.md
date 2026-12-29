#### [DiGi\.Harness\.WebAPI](DiGi.Harness.WebAPI.Overview.md 'DiGi\.Harness\.WebAPI\.Overview')

## DiGi\.Harness\.WebAPI\.Enums Namespace
### Enums

<a name='DiGi.Harness.WebAPI.Enums.AssistantAccess'></a>

## AssistantAccess Enum

What the operator lets an account do with the assistant\. The numbers are those of the user service\.

```csharp
public enum AssistantAccess
```
### Fields

<a name='DiGi.Harness.WebAPI.Enums.AssistantAccess.Undefined'></a>

`Undefined` 0

Never set; no assistant\.

<a name='DiGi.Harness.WebAPI.Enums.AssistantAccess.Off'></a>

`Off` 1

No assistant\.

<a name='DiGi.Harness.WebAPI.Enums.AssistantAccess.OwnModels'></a>

`OwnModels` 2

Only models the user connects and pays for\.

<a name='DiGi.Harness.WebAPI.Enums.AssistantAccess.AllModels'></a>

`AllModels` 3

Own models and the models the operator pays for\.

<a name='DiGi.Harness.WebAPI.Enums.ClientToolAnswer'></a>

## ClientToolAnswer Enum

The outcome of a page's answer to a client tool call \([Answer\(this ChatSession, ToolResultContent\)](DiGi.Harness.WebAPI.md#DiGi.Harness.WebAPI.Modify.Answer(thisDiGi.Harness.WebAPI.Classes.ChatSession,DiGi.Harness.Classes.ToolResultContent) 'DiGi\.Harness\.WebAPI\.Modify\.Answer\(this DiGi\.Harness\.WebAPI\.Classes\.ChatSession, DiGi\.Harness\.Classes\.ToolResultContent\)')\)\.

```csharp
public enum ClientToolAnswer
```
### Fields

<a name='DiGi.Harness.WebAPI.Enums.ClientToolAnswer.Undefined'></a>

`Undefined` 0

No outcome: the session or the answer is missing\.

<a name='DiGi.Harness.WebAPI.Enums.ClientToolAnswer.Accepted'></a>

`Accepted` 1

The answer was handed to the waiting call\.

<a name='DiGi.Harness.WebAPI.Enums.ClientToolAnswer.Unknown'></a>

`Unknown` 2

No call of that id is waiting: it is unknown, it timed out, or its turn was cancelled\.

<a name='DiGi.Harness.WebAPI.Enums.ClientToolAnswer.Answered'></a>

`Answered` 3

The call has already been answered\.