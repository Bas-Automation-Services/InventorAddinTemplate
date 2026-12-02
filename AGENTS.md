# MyAddin: guide for AI coding agents

An Autodesk Inventor add-in (Inventor 2024-2027) in C#, built on the BasAutomation.Inventor
libraries. This file is the project's rules for coding agents: Codex, Copilot, Cursor and
Gemini read it directly, Claude Code reads it through `CLAUDE.md`.

## Projects

| Project | What goes in it | May reference Inventor |
|---|---|---|
| `MyAddin.Core` | Models, interfaces, settings, pure logic | **No** |
| `MyAddin.Core.Tests` | xUnit tests for `.Core` | No |
| `MyAddin.Inventor` | Implementations of `.Core` interfaces that call the Inventor API | Yes |
| `MyAddin.Inventor.IntegrationTests` | Tests against a running Inventor | Yes |
| `MyAddin.UI` | WPF pages, view models (CommunityToolkit.Mvvm), the shell window | **No** |
| `MyAddin.Implementation` | The plugin: ribbon commands, service registration | Yes |
| `MyAddin.Addin` | The COM shim Inventor loads. It loads `.Implementation` in its own load context | Only the loader |
| `ConsoleApp` | Runs `.Inventor` code against a running Inventor, without restarting it | Yes |
| `Executable` | Runs the UI without Inventor, on design-time stand-ins | No |

## The layering rule

Inventor types (`Inventor.*`, the interop, `InventorClient`) appear **only** in `.Inventor`,
`.Implementation`, `ConsoleApp` and the integration tests. `.Core` and `.UI` never see them,
not even an enum: map to your own types (see `DocumentKind`). That is what makes `.Core`
unit-testable and lets the UI run in `Executable`.

Every feature follows the same path, and the sample **Document info** command shows all of it:

1. `.Core`: an interface and Inventor-free models (`IActiveDocumentReader`, `DocumentSummary`).
2. `.Inventor`: the implementation (`ActiveDocumentReader`), registered in
   `ServiceCollectionExtensions.AddInventorServices()`.
3. `.Implementation`: a command that only knows the interface (`DocumentInfoCommand` calls
   `GetService<IActiveDocumentReader>()`).
4. `.Core.Tests`: unit tests for the logic. `.Inventor.IntegrationTests`: a test for the
   Inventor part.

## Workflows

Step-by-step recipes. Claude Code runs them as skills; other agents: read and follow the file.

| Task | Recipe |
|---|---|
| Add a ribbon button / command | `.claude/skills/add-command/SKILL.md` |
| Add a page to the WPF window | `.claude/skills/add-page/SKILL.md` |
| Check Inventor code against a running Inventor | `.claude/skills/try-in-inventor/SKILL.md` |

## Build and test

Inventor must be installed: the projects compile against the interop in
`C:\Program Files\Autodesk\Inventor <version>\Bin\Public Assemblies`. The BasAutomation.Inventor
libraries are a git submodule in `Inventor\`, built from source with the add-in. If `Inventor\`
is empty, run `git submodule update --init`.

```
dotnet build MyAddin.sln -c Debug -p:InventorVersion=2026
dotnet test src/MyAddin.Core.Tests -p:InventorVersion=2026
```

- `InventorVersion` is 2024, 2025, 2026 (default) or 2027. 2024-2026 build for .NET 8;
  2027 builds for .NET 10 and needs the .NET 10 SDK.
- **Every build deploys** the add-in to `C:\ProgramData\Autodesk\ApplicationPlugins\MyAddin\`,
  where Inventor loads it at startup. A running Inventor locks those DLLs and the copy fails.
  To only compile, add `-p:DevDeployBundle=false`. To get a change into Inventor, the user
  closes Inventor, you build, the user starts Inventor.
- Unit tests need no Inventor. Integration tests and `ConsoleApp` attach to a running Inventor:
  ask the user before running them (see `try-in-inventor`).

## Inventor API rules

- **Don't guess API members.** The Inventor API is large and its names are not what you'd
  expect. Check the signature in the interop (`Autodesk.Inventor.Interop`) or the Inventor API
  reference (help.autodesk.com, "Inventor API Reference") before you use a member.
- **Units:** the API always works in database units, whatever the document shows:
  length in **cm**, mass in **kg**, angles in **radians**. Convert for display with
  `doc.UnitsOfMeasure` (`ConvertUnits`, `GetStringFromValue`).
- **Collections are 1-based** (`Item(1)` is the first). `foreach` and `.Cast<T>()` work.
- **The document to act on** is usually `InventorClient.GetActiveEditDocument()`, not
  `Application.ActiveDocument`: when the user edits a part inside an assembly, the edit
  document is the part. Check `DocumentType` before casting; drawings have no
  `ComponentDefinition`.
- **One undo step per action:** wrap model changes in
  `InventorTransaction.Wrap(() => ..., doc, "Name shown in Undo")`.
- **No dialogs during batch work:** `SilentOperation.Wrap(() => ...)`. Progress:
  `InventorStatusBarProgressBar`.
- **iProperties:** use the typed names, `doc.GetPropertyValue(InventorPropertyName.PartNumber)`
  and `doc.SetProperty(...)`, not property-set strings.
- **Inventor's thread only.** Call the API from the command's thread. No `Task.Run`,
  `Parallel` or background threads around API calls.
- **Don't keep COM objects** (`Document`, `ComponentOccurrence`, ...) in fields or singletons
  across commands. Resolve them again when a command runs; the user may have closed them.
- Commands: `CanExecute()` is checked before `Execute()`; an exception from `Execute()` is
  caught and logged by the ribbon, so don't wrap it in try/catch just to log.

## Conventions

- .NET 8/10, C# with nullable reference types, implicit usings, file-scoped namespaces.
- Services: Inventor services in `AddInventorServices()`, UI services, pages and view models in
  `MyAddin.UI/ServicesHelper.cs`. Commands are created by the ribbon, not by DI: they get
  services through `GetService<T>()`.
- Logging: inject `ILogger<T>`; commands have a `logger` field (may be null before startup).
  Logs go to `%APPDATA%\MyAddin\logs` (`AppDataFolder` in `src/MyAddin.Core/appSettings.json`).
- User settings: `AppSettings` in `.Core`, stored as `settings.json` in the app data folder.
- Package versions live in `Directory.Packages.props` (central package management), not in
  the `.csproj` files. Packages the libraries also use get their version from
  `Inventor\Build\Packages.Shared.props`; add only new packages to `Directory.Packages.props`.

## Never

- Never reference Inventor from `.Core` or `.UI`.
- Never change `AddInClientId` in `Implementation/Plugin.cs`, the `[Guid]` on
  `Addin/Plugin.cs`, or the GUIDs in `installer/`: installed copies and upgrades depend on
  them. The two add-in ids must stay equal.
- Never add references to `MyAddin.Addin`: it runs in Inventor's shared load context.
- Never edit files in `Inventor\`: it is the libraries' submodule, shared with other add-ins.
- Never commit Autodesk's interop DLLs; they are not redistributable.
- Never run code that changes documents in the user's Inventor session without asking.

## Done means

The solution builds for the default Inventor version, the unit tests pass, new logic in
`.Core` has tests, and Inventor code has been checked through `ConsoleApp` or an integration
test (with the user's OK), or you said that it hasn't.
