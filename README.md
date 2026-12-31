# DiGi.Harness.WebAPI

The ASP.NET layer of [DiGi.Harness](https://github.com/DiGi-Organization/DiGi.Harness): a chat endpoint any DiGi web host can add.

- **`HarnessChatController`** (`harness/harnesschat`): the configuration, chat sessions, a `text/event-stream` endpoint that streams one turn of the agent loop, and `sessions/{id}/export?mode=Messages|Full`, which downloads the chat as a JSON `ConversationExport` (Full adds the complete thinking, tool calls and tool results, for handing to a model).
- **Thinking visibility** is filtered on the server: `Full`, `Summary` or `None`.
- **`IHarnessHost`** is what each host implements: who the user is, which tools that user gets, and the system prompt. Nothing project-specific lives here.
- **`ChatSessionStore`** keeps sessions in memory, owned by a user and expiring after an idle time.
- **`wwwroot/js/harness-chat-core.js`** is a framework-free chat widget: live status, elapsed time, the tool-call history, a thinking-visibility selector, a Stop button, and an Export button (right of New chat) that asks *Messages only* (default) or *Full*. In an answer, `[label](address)` and bare addresses become links that open in a new tab; only absolute `http(s)` addresses do. Hosts copy it in with a build target.
- **Client tools** run in the browser, so the model can act on state only the page holds (a 3D View's document, selection or camera). See below.

## Own models

A host that implements `IHarnessModelHost` (the address of the user service) also serves the routes about a user's own AI models. A host without it answers them 404.

| Route | Does |
|---|---|
| `GET harness/harnesschat/services` | The cloud services of `UserProviders` (`Name`, `DisplayName`, `KeyUri`) |
| `POST harness/harnesschat/models/available` | The models a key may use: `{ "provider", "key" }` (not kept) or `{ "id" }` of a connection |
| `POST harness/harnesschat/models/{id}/test` | One call with the assistant's instructions and tool descriptions; stores and answers `{ "TestResult" }` |

- Both `POST` routes need a session whose password was entered within the last hour, take JSON only, refuse the assistant (`X-DiGi-Subject`) and are limited to 10 an hour per account, counted in memory.
- A running test sends a space every 15 seconds ahead of its JSON, so a proxy does not give up on it, and ends after 2 minutes.
- The server needs the secrets that open the stored keys (`ModelKeys.json`, `DIGI_MODEL_KEYS_PATH`).

A service a user may connect is an entry of `UserProviders` in `Harness.json`. Add one only after the test has passed with it:

```json
{ "Name": "anthropic", "DisplayName": "Anthropic", "Protocol": "Anthropic", "BaseUri": "https://api.anthropic.com", "KeyUri": "https://console.anthropic.com/settings/keys" }
```

For OpenAI itself add `"SendMaxCompletionTokens": true`: its newer models refuse `max_tokens`. Leave it out for services that know only `max_tokens`.

### Chat on a host with own models

`AllowedUserIds` is not read. The account's access, its limits and today's use come from the user service at each message.

| Access of the account | Chat |
|---|---|
| All models | The operator's models and the user's own |
| Own models | The user's own models only |
| Anything else, or unreadable | None |

- A session may use `own:<id>`; the key is opened for one turn and never kept. A removed connection answers 410.
- `configuration` also lists connections that cannot be used, with the reason in `Unusable`. An unusable default stays the default and is refused (409); another model never takes its place.
- `configuration` answers 503 when the user's own models cannot be read, so their default is never replaced by the operator's.
- `configuration` answers `HourMessages`, the messages of the last hour this site counts against `assistant.messagesPerHour`; the settings page draws its bar from it.
- `Service` names where a model runs. For the operator's models it is the entry of `UserProviders` with the same host; without one the panel shows the model's display name.
- A service that asks to wait (429) is `TooManyRequests`, a used-up credit `LimitReached`, a request it refuses itself (too long, region not served) `RequestRefused`, and a fault of the host itself `HostFault`.
- A message is counted before the first model call, its tokens after each call. A stopped or broken-off answer counts too, with an estimate where the service had not reported its tokens. The hourly count is kept in memory, the daily counts by the user service.
- A refusal answers `{ "Reason", "Message" }`, which the chat page shows. No other model ever answers in place of the chosen one.

## Client tools

Rules and the threat model: `Coding - AI Assistant.md` §5 in DiGi.Maintenance.

1. **The page declares tools by name.** Each `POST sessions/{id}/messages` may carry `ClientTools`: up to 64 names.
   Each item is a name, or an object with a `name`, such as the items `listTools()` returns. Only the names are read.
   An invalid declaration answers 400.
2. **The host supplies the definitions.** It implements `IHarnessClientToolHost` next to `IHarnessHost`.
   - `ClientToolsAsync` returns the host's own definition for each declared name it allows. No description or schema
     written by the page reaches the model's tool list.
   - Give the user allowlist its own key: empty means nobody.
   - A host without the interface, such as DiGi.GIS.WebAPI.UI, gets no client tools and works as before.
   - A name that collides with a server tool, or that the page did not declare, is dropped.
3. **The model calls a tool.** The tools become `ClientTool`s for that turn.
   - The client calls of one step go to the page one at a time, in the model's order.
   - A call is registered on the session, then streams `ClientToolCallEvent { ToolUseId, Name, InputJson }`, then
     starts its timeout.
   - After a failed call, the later client calls of the step answer "Not run" without reaching the page.
4. **The page answers** with `POST sessions/{id}/toolresults`, body `{ "ToolUseId", "Content", "IsError" }`.
   - `Content` is a string, or any JSON, which is passed on as JSON text.
   - The action never takes the session's turn lock.
   - Statuses: 204 accepted; 400 without an id; 401; 404 for an unknown, foreign or expired session, or an id that is
     not waiting; 409 already answered; 413 above 256 KiB.
5. **A call ends in exactly one way:**
   - the page's answer;
   - an error result after `ChatSessionStore.ClientToolTimeout` (`Constants.Default.ClientToolTimeoutSeconds`, 120 s);
   - an error result when the session closes (`ChatSession.Closed`: deleted, evicted by a newer session, or expired);
   - a cancelled turn, which removes the call and rethrows.

```csharp
public sealed class View3DHarnessHost : IHarnessHost, IHarnessClientToolHost
{
    // The host's own definitions, for example generated at build time from the edit framework's listTools().
    private static readonly Dictionary<string, ToolDefinition> toolDefinitions = [];

    // UserAsync, ToolsAsync and SystemPromptAsync as for any host.

    public Task<IReadOnlyList<ToolDefinition>> ClientToolsAsync(HttpContext httpContext, HarnessUser harnessUser, IReadOnlyList<string> names, CancellationToken cancellationToken = default)
    {
        List<ToolDefinition> result = [];
        foreach (string name in names)
        {
            if (toolDefinitions.TryGetValue(name, out ToolDefinition? toolDefinition))
            {
                result.Add(toolDefinition);
            }
        }

        return Task.FromResult<IReadOnlyList<ToolDefinition>>(result);
    }
}
```

In the page, `harness-chat-core.js` sends the names of `definitions`:
- It calls `run(name, input)` for each `ClientToolCallEvent`.
- It posts what `run` returns, or the error message with `IsError` when `run` throws. `runTool` returns
  `{ ok: false }` on a refusal instead of throwing, so the adapter must throw.
- Each call's tool row shows *in the page…*, then ok or failed.
- A call that ran after Stop (its answer gets 404) stays applied and is marked *applied after stop*.

```js
const chat = DiGiHarnessChat.create(container, {
    clientTools: {
        definitions: digiEdit.listTools(),
        run: async (name, input) => {
            const outcome = await digiEdit.runTool(name, input);
            if (!outcome.ok) {
                throw new Error(outcome.error);
            }

            return outcome.result;
        },
    },
});
```

## 💻 Coding Guidelines for Developers & AI Agents

All developers and AI agents follow these always-applicable rules (Visual Studio 2026, C#). Task-specific detail lives in
the guidelines listed in §9 — read the one matching the task.

### 1. General coding standards
1. **English only** — identifiers and comments.
2. **No `var`** unless the compiler forces it; target-typed `new()` (`PointNode pointNode = new();`, avoids IDE0090) and
   collection expressions (`List<int> numbers = [];`, avoids IDE0028).
3. **Naming:** camelCase starting with the type name, `_`-suffixed qualifier when needed (`PointNode pointNode_Base`); an
   acronym type lowercases only its first letter (`gISPostgreSQLConverterManager`). Collections: pluralized element type
   (`filterConditions`, `point3Ds` — not `listConditions`). A property named after its unique, descriptive type
   (`public AggregateFunction AggregateFunction { get; set; }`). Primitives: plain camelCase.
4. **Zero warnings/analyzer messages.**
5. **Block-scoped namespaces** (`namespace DiGi.Domain { ... }`); file-scoped are prohibited (`.editorconfig`). Every
   repository builds at `LangVersion latest` with `AnalysisLevel latest-recommended` (template props); core libraries
   target `netstandard2.0` — use `System.Threading.Lock` only in net9+ projects.
6. **Parameter line breaks (`<= 7` rule, `DIGI0001`):** ≤ 7 parameters on one line however long; ≥ 8 one per line. Line
   length is never the trigger. Call sites prefer one line; multi-line for complex expressions, lambdas, initializers.
   ```csharp
   public void Calculate(double centerX, double centerY, double radius, double? storeyHeight = null)
   ```
7. **Async method names end with `Async`.**
8. **`CancellationToken` is always the LAST parameter (CA1068)** — every method and overload; add new optional parameters
   before it and reorder the `<param>` tags. At call sites **name every argument after a skipped default**
   (`commandTimeout: 30`, `cancellationToken: cancellationToken`) so an inserted parameter fails to compile instead of
   rebinding. Detect: `grep -rnE "CancellationToken [a-zA-Z_]+( = default)?, " --include=*.cs .`
   ```csharp
   public static async Task<bool> ClearAsync(NpgsqlConnection? npgsqlConnection, string tableName, int commandTimeout = 30, CancellationToken cancellationToken = default)
   ```
9. **Simplify member access (IDE0002) — then rebuild.** C# binds the first segment innermost-outwards with no fallback:
   from `DiGi.GIS.PostgreSQL.UI.Classes`, `WebAPI` is `DiGi.GIS.WebAPI`, so `DiGi.WebAPI.Query.GetAsync` keeps its prefix.
   When same-named extension methods can both apply, call the intended one fully qualified — the `using` decides silently.
10. **Separate projects**, not one monolithic solution.
11. **Output optimization:** no filler; only the necessary code, logic or explanation.
12. **Temporary code carries `TODO [MarkerName]:`** — a PascalCase name of the **migration**, reused at every site so one
    `grep` is the deletion checklist, stating the observable **removal condition** and the tracking issue. A workaround
    for another DiGi repository's defect is temporary too (removal condition = the upstream fix). Never tag permanent code.
13. **`ToString()` is not a key** — identity strings render through `CultureInfo.InvariantCulture` (`"R"` with `-0.0`
    folded, `G29` for `decimal`); `pl-PL` files `[0,5, 12,25]` and nothing throws. Reference: `DiGi.Typology.Visual.Query.Key`.
14. **A member resolved by name through reflection is a contract on the whole hierarchy** — document it at both ends,
    probe `GetMethod` rather than reason about it.
15. **No caching in an optimization unless the request explicitly allows it** — remove allocations and repeated
    enumeration first; propose a cache with its measurement and ask.
16. **Log through `Serilog.Modify.Log`** with structured templates (`"{Type}: … {CountyId}"`, never interpolation);
    `Log(exception, …)` always logs at Error.
17. **Rethrow only a requested cancellation:**
    `catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }` before any general catch.

### 2. Architecture (DiGi.Core pattern)
Data models are anemic; behavior is static extension methods. Never a service/manager class for behavior (process-wide
registries are `*Manager`s on `Settings` or DI singletons).
- **`/Classes`** (`[Project].Classes`), **`/Interfaces`**, **`/Enums`**. Category folders (`Classes/Options`,
  `/BackgroundTask`, `/Result`, `Convert/ToX`) add **no** namespace segment — it would change the `_type` discriminator.
- **`Query`** (read-only, property-like names: `BoundingBox()`, only `Is`/`Has`/`Try` prefixes), **`Modify`** (mutates),
  **`Create`** (builds), **`Convert`** (`/Convert/To[TargetArea]/[TargetType].cs`, `ToSystem_String`, `ToEPW_DateTime`) —
  `Convert` is the first choice for any conversion, never an instance method on the model.
- **Interface-contract members are instance methods on the class** — geometry primitives (`Polygon2D`, `Circle2D`, …
  implementing `IBoundable2D`, `ITransformable2D`, `IClosedCurve2D`) are deliberately not anemic; never move them.
- **Constructors stay cheap** (assign and clone only); validation and cleanup go in a `Create` factory named after the
  type, returning `null` for invalid input — materialise → clean up → then validate.
- **One public method per file** in `/Query`, `/Modify`, `/Create` (overloads together); nested types in
  `[Outer].[Inner].cs`; **no private methods** in these classes (public helper or local function).
- **`IResult` types end in `Result`** (`TerrainPointDensityResult`); the name is wire contract, so existing violations are
  not renamed opportunistically.
- Enums start with `Undefined` (`-1` only where `0` is real); tolerances come from `DiGi.Core.Constants.Tolerance`
  (`Distance` 1e-6, `MicroDistance`, `MacroDistance`, `Angle`).

### 3. Project assets — `files/` vs `user files/` (never commit secrets)
Committed, non-sensitive deployment assets go in `files/`; **secrets, credentials, machine-specific settings and
generated reports go in the git-ignored `user files/`** (`[Uu]ser [Ff]iles/` in `.gitignore`; verify with
`git check-ignore -v "user files/x.conf"`). Both are copied flat into the output (`CopyUserFiles` runs after `CopyFiles`,
so `user files/` wins) — and `user files/` **ships** with every deploy, so training data and model variants live outside
the workspace. A file a build copies into a project (`gltf-viewer-core.js`, `gis-theme.css`) is edited only at its source.

### 4. Host dependencies — `HintPath` drops a library's NuGet packages
DiGi projects reference each other by `HintPath`, which NuGet and MSBuild cannot follow: a host must **re-declare every
package its libraries need, at the same version** (unless its framework provides it), or it fails at run time with a
`FileNotFoundException` per item — a **partial result reported as success**. `dotnet test` never rebuilds the library
under test: build it first. Verify with `CheckHostDependencies.ps1`.

### 5. References (`IReference` / `IUniqueReference`)
**Never compare two interface-typed references with `==`** (a silent reference comparison; accessors clone per call).
Use `Core.Query.Equals(reference_1, reference_2)`.

### 6. Serialization (`SerializableObject`)
A serializable class implements `I<Project>SerializableObject`, keeps `private readonly` fields tagged
`[JsonInclude, JsonPropertyName(nameof(Prop))]`, exposes them as `[JsonIgnore]` get-only properties, uses
`DateTimeOffset` for dates, and has exactly three constructors:
```csharp
public Holiday(string? name, string? date)
{
    this.name = name;
    this.date = date;
}

public Holiday(Holiday? holiday) : base(holiday)
{
    if (holiday != null)
    {
        name = holiday.name;
        date = holiday.date;
    }
}

public Holiday(JsonObject? jsonObject) : base(jsonObject) { }
```
Copy constructor: primitive lists `new List<T>(source)`, nested objects `Core.Query.Clone(item)` element by element.

### 7. Documentation and tests
- **XML docs:** every public member, params in signature order, one `<summary>`, no blank lines (`<para>`), no docs on
  `partial` declarations. Read `documentation/API/<Assembly>/` before opening `.cs` source.
- **xUnit:** `[ProjectName].xUnit`, `public partial class Facts` in `/Facts`, a `<summary>` on every fact, shared fixtures
  in `DiGi.Test/files/`, written reports in `DiGi.Test/user files/reports/`. Every serializable class gets a fact ending in
  `Core.xUnit.Query.SerializationCheck(instance)` **plus** a direct copy-constructor assertion. Tolerance facts test just
  inside and just outside; benchmarks are measured in isolation with a warm-up. Slow facts are `[MediumFact]`/`[LongFact]`.
- **Interactive front ends** are verified in a real browser (Playwright), asserting rendered output, not state flags.

### 8. Branches and releases
Work is committed on the active version branch (the highest bare SemVer branch, e.g. `0.8.5`) — no feature branch,
worktree or pull request unless asked; push only when asked. **A version bump / release runs only on an explicit request:**
merge the version branch into `main`, bump the patch (`0.8.2` → `0.8.3`), branch it off `main`, update
`Directory.Build.props` `<Major>`/`<Minor>`/`<Build>`, push both (`git push -u origin <version_branch>`).

### 9. Full guideline set
Canonical, task-specific guidelines live in `DiGi.Maintenance/documentation/AI Guidelines/` (relative to the workspace
root) and are mirrored per repository as skills under `.agents/skills/<skill-name>/SKILL.md`.
A repository may have guidelines of its own in `<Repository>/documentation/AI Guidelines/README.md`; read that index too for
every repository in scope, when it exists. Its own scripts are indexed in `<Repository>/Scripts/README.md`.

| Guideline | Read it when |
|---|---|
| `Coding - General.md` | Writing or editing any C# code. |
| `Coding - Serialization.md` | Creating or changing a serializable type or options class; debugging a JSON round trip. |
| `Coding - Host Dependencies.md` | Adding a NuGet package; a host failing with `FileNotFoundException` or a partial result; `CS0012`/`CS0246` build walls. |
| `Coding - Project Setup.md` | New project or repository, `.editorconfig`, `Directory.Build.props`, analyzers. |
| `Coding - Automatic Tests.md` | Writing xUnit facts. |
| `Coding - Performance.md` | Optimizing, benchmarks, parity tests, the wiki `Benchmark.md` page. |
| `Coding - References.md` | Comparing or keying an `IReference` / `IUniqueReference`. |
| `Coding - Geometry.md` | Orienting, closing, triangulating, hashing or sweeping geometry. |
| `Coding - Grasshopper.md` | Grasshopper/Rhino plug-in components. |
| `Coding - Background Tasks.md` | Tray-application background tasks and their dialogs. |
| `Coding - WPF Deferred Loading.md` | A WPF window needing slow data; WPF layout checks. |
| `Coding - YOLO.md` | The YOLO Year Built detector. |
| `Coding - Laya.md` | The Laya decision model. |
| `Coding - WebAPI GLTF.md` | Web APIs on the `DiGi.GLTF` 3D framework; shared front-end assets of the web hosts. |
| `Coding - WebAPI Contracts.md` | Changing a WebAPI route/parameter/controller or writing an HTTP client. |
| `Coding - WebAPI Simple Authorization.md` | API-key tiered authorization. |
| `Coding - WebAPI Access Tokens.md` | Personal access tokens: accepting one on a route, a new scope, the Settings page, calling an API with one. |
| `Coding - Settings Pages.md` | Adding or renaming a tab of a settings page or a link to one; what a sub-tab's hash is. |
| `Coding - Web Sessions.md` | A web page or site with a sign-in: private pages, log out, an ended session, unsaved work. |
| `Coding - UI Styles.md` | A message, banner, warning or details pane on a web page or in the DiGi Node tray: blue / amber / red, theme colours. |
| `Coding - AI Assistant.md` | Building or extending the AI Assistant: harness tools, browser client tools, generated code, users' own models. |
| `Coding - Deployed WebAPI.md` | Testing against `api.digiproject.uk`; which server runs what. |
| `Coding - Browser Testing.md` | Verifying interactive front-end behaviour in a real browser. |
| `Coding - GIS Administrative Data.md` | Anything keyed by a county code or id; the Subdivision layer. |
| `Coding - PostgreSQL.md` | PostgreSQL/Npgsql code, production vs development databases. |
| `Coding - PostgreSQL Distributed Queue Processing.md` | Distributed claim/acknowledge update queues. |
| `Coding - XML Documentation.md` | Reading generated API docs; adding or auditing XML docs. |
| `GitHub - Branches and Commits.md` | Where to commit, the pre-commit sweep, plan files, pulling all repos, releases. |
| `GitHub - Issues.md` | Creating, editing, verifying and closing issues; dependencies. |
| `GitHub - Labels.md` | Labels and the mandatory `ai: *` tier. |
| `GitHub - Sub-Issues.md` | Sub-issues for a multi-repository feature. |
| `GitHub - Workspace Setup.md` | Folder layout and new-machine setup. |
| `GitHub - Wiki.md` | Editing wiki pages. |
| `Maintenance - Scripts.md` | `DiGi.Maintenance/Scripts` or `<Repository>/Scripts`; scripted edits and line endings. |
| `Maintenance - Local Model Server.md` | Delegating to the local LM Studio model; drafting one file behind a build gate (`draft`, `ledger`); sizing a sub-agent task. |
| `Maintenance - AI Guidelines Propagation.md` | Adding, splitting or removing a guideline. |

> **One data rule worth knowing before it bites you:** a GIS county `code` does **not** identify one row — 406 county
> rows (one per polygon part) cover 380 codes. Key every write and lookup by county **`id`**, give every
> `LIMIT`/`FirstOrDefault` an `ORDER BY`, never deduplicate those rows, resolve every item's part against `building_2d`
> whatever number of ids arrived, and read building-keyed tables with `fallbackByReference: true`
> (`Coding - GIS Administrative Data.md`).
