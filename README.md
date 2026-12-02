# Inventor Add-in Template

A `dotnet new` template for Autodesk Inventor add-ins (2024-2027), with the layering, loader,
tests, installer and AI-agent instructions already in place.

![A new add-in's ribbon tab in Inventor](docs/images/inventor-ribbon.png)

*A new add-in called `Contoso.Widgets` in Inventor 2026, straight from the template: its ribbon
tab with the two sample commands.*

<table>
  <tr>
    <td><img src="docs/images/document-info.png" alt="The Document info command" width="283"></td>
    <td><img src="docs/images/document-window.png" alt="The Document window command" width="470"></td>
  </tr>
  <tr>
    <td><em>Document info: a command that reads the active document.</em></td>
    <td><em>Document window: the WPF shell window with its start page.</em></td>
  </tr>
</table>

A new add-in comes with:

- A ribbon tab with a sample **Document info** command, which reads the active document's part
  number, description and mass.
- A WPF shell window with page navigation, opened by the sample **Document window** command; its
  start page shows the same document info.
- Dependency injection, configuration, user settings and Serilog logging.
- An isolated loader: a small COM shim loads the add-in in its own `AssemblyLoadContext`, so its
  dependencies don't clash with other add-ins.
- One build per Inventor version: .NET 8 for 2024-2026, .NET 10 for 2027.
- Unit tests, Inventor integration tests, and a console app to try code against a running
  Inventor.
- An Autodesk app bundle (`PackageContents.xml`) and a script that builds a WiX installer (MSI).
- Instructions and skills for AI coding agents.

It is built on the [BasAutomation.Inventor](https://github.com/Bas-Automation-Services/BasAutomation.Inventor)
libraries, which a new add-in includes as a git submodule and builds from source.

## Ready for AI coding agents

Every new add-in comes with instructions that Claude Code, Codex, GitHub Copilot, Cursor and
Gemini pick up by themselves. The agent learns the project's rules before it writes code:

- **`AGENTS.md`**: what goes in which project, the one rule that keeps the add-in testable
  (no Inventor types in `.Core` and `.UI`), how to build and test, and the Inventor API traps
  agents fall into: database units (cm, kg, radians), 1-based collections, the edit document
  vs. the active document, transactions for undo, Inventor's UI thread, never guessing API
  members.
- **`CLAUDE.md`**: loads `AGENTS.md` for Claude Code.
- **Skills** in `.claude/skills/`, which other agents can read as step-by-step recipes:

  | Skill | What the agent does |
  |---|---|
  | `add-command` | Adds a ribbon button the project's way: interface in `.Core`, Inventor code in `.Inventor`, the command, unit tests |
  | `add-page` | Adds a WPF page and view model to the shell window, with design-time data so it runs without Inventor |
  | `try-in-inventor` | Checks Inventor code against your running Inventor through `ConsoleApp` or the integration tests, after asking you first |

Ask for "a button that exports the selected parts to STEP" and the agent knows where each
piece goes, how to check it, and what it must not touch: the add-in ids, the installer GUIDs
and your open documents.

## Get started

You need Autodesk Inventor (2024, 2025, 2026 or 2027), the .NET 8 SDK (and the .NET 10 SDK
for Inventor 2027) and git.

1. **Get the template** and install it in `dotnet new`:

   ```
   git clone https://github.com/Bas-Automation-Services/InventorAddinTemplate
   dotnet new install .\InventorAddinTemplate
   ```

2. **Create an add-in:**

   ```
   dotnet new inventor-addin -n Contoso.Widgets --Company "Contoso" --CompanyUrl https://contoso.com --SupportEmail support@contoso.com
   cd Contoso.Widgets
   ```

3. **Add the libraries** as a git submodule in `Inventor\`. The add-in builds them from source,
   together with its own projects:

   ```
   git init
   git submodule add https://github.com/Bas-Automation-Services/BasAutomation.Inventor Inventor
   ```

4. **Build.** This builds for Inventor 2026 (the default) and deploys the add-in to where
   Inventor loads it. Close Inventor first, then start it again to see the new ribbon tab.

   ```
   dotnet build Contoso.Widgets.sln
   ```

Or open `Contoso.Widgets.sln` in Visual Studio and build there.

| `dotnet new` option | Used for | Default |
|---|---|---|
| `-n`, `--name` | Projects, namespaces, add-in name, installer | `InventorAddin1` |
| `--Company` | Assembly info, add-in manifest, installer | `My Company` |
| `--CompanyUrl` | Autodesk app package | `https://example.com` |
| `--SupportEmail` | Autodesk app package | `support@example.com` |

Every new add-in gets new GUIDs: the COM class id, the installer product and upgrade codes,
and the solution's project ids.

Someone else cloning your add-in gets the libraries with it:
`git clone --recurse-submodules <your repo>`, or `git submodule update --init` after a plain
clone. Without them the build stops with a message that says so.

## What you get

For `-n Contoso.Widgets`:

```
Contoso.Widgets/
├── AGENTS.md, CLAUDE.md               Rules for AI coding agents
├── .claude/skills/                    add-command, add-page, try-in-inventor
├── Contoso.Widgets.sln
├── Directory.Build.props              Name, company, Inventor version (default 2026), target framework
├── Directory.Packages.props           Packages this add-in adds; the libraries' versions come from Inventor\
├── build-msi.ps1                      Builds every Inventor version and the MSI
├── Inventor/                          The BasAutomation.Inventor libraries (git submodule, step 3)
├── installer/
│   ├── PackageContents.xml            Autodesk app bundle manifest: one entry per Inventor version
│   └── Product.wxs                    WiX source for the MSI
└── src/
    ├── Contoso.Widgets.Core/          Models, interfaces, settings. No Inventor
    │   ├── Documents/                 DocumentSummary, IActiveDocumentReader
    │   ├── AppSettings.cs             User settings, stored as settings.json
    │   └── appSettings.json           App configuration (AppDataFolder)
    ├── Contoso.Widgets.Core.Tests/    xUnit tests for .Core
    ├── Contoso.Widgets.Inventor/      Inventor API code
    │   ├── Documents/                 ActiveDocumentReader : IActiveDocumentReader
    │   └── ServiceCollectionExtensions.cs   AddInventorServices(): registers the above
    ├── Contoso.Widgets.Inventor.IntegrationTests/   Tests against a running Inventor
    ├── Contoso.Widgets.UI/            WPF. No Inventor
    │   ├── ShellWindow.xaml           The window: navigation, status bar
    │   ├── Views/, ViewModels/        StartPage + StartViewModel (CommunityToolkit.Mvvm)
    │   ├── Design/                    Design-time stand-ins for the .Core interfaces
    │   └── ServicesHelper.cs          Registers pages, view models, UI services
    ├── Contoso.Widgets.Implementation/   The plugin
    │   ├── Plugin.cs                  RibbonPluginBase: settings, logging, services
    │   ├── CommonRibbonElements.cs    Your ribbon tab and panels
    │   └── Samples/                   Document info and Document window commands
    ├── Contoso.Widgets.Addin/         The COM shim Inventor loads
    │   ├── Plugin.cs                  [Guid] + RibbonPluginShim: loads .Implementation
    │   └── Autodesk.Contoso.Widgets20xx.Inventor.Addin   Add-in manifest per Inventor version
    ├── ConsoleApp/                    Runs .Inventor code against a running Inventor
    └── Executable/                    Runs the UI without Inventor, on the design-time stand-ins
```

## How the projects fit together

```
             .Core  (models, interfaces, logic; no Inventor)
            ↗   ↑   ↖
     .Inventor  .UI   .Core.Tests
            ↖   ↗
       .Implementation  (plugin, commands)  ◄── loaded by .Addin (COM shim)
```

Every feature takes the same path, and the sample **Document info** command shows all of it:

1. **`.Core`**: an interface and Inventor-free models. `IActiveDocumentReader` returns a
   `DocumentSummary` record, with its own `DocumentKind` enum instead of Inventor's.
2. **`.Inventor`**: the implementation. `ActiveDocumentReader` reads the document through the
   Inventor API and is registered in `AddInventorServices()`.
3. **`.Implementation`**: a command that only knows the interface:

   ```csharp
   public class DocumentInfoCommand : ServiceAwareButtonCommandBase
   {
       public override void Execute()
       {
           var summary = GetService<IActiveDocumentReader>().Read();
           MessageBox.Show(summary?.ToString() ?? "No document is open.", DisplayName);
       }

       public override bool CanExecute() => InventorClient.Application.ActiveDocument is not null;
       public override string DisplayName => "Document info";
       public override Icon Icon => Properties.Resources._null;
   }
   ```

   Its `CommandDefinition` says where the button goes (`RibbonLocations`). The plugin picks up
   every `CommandDefinition` in the assembly; there is nothing to register.
4. **Tests**: `.Core.Tests` tests the logic on `DocumentSummary`, the integration tests run
   `ActiveDocumentReader` against Inventor.

Because `.Core` and `.UI` never see Inventor, the logic is unit-testable and the UI runs in
`Executable` with the stand-ins from `.UI/Design/`.

## How it loads in Inventor

Inventor loads add-ins through COM into one shared process, so two add-ins that ship
different versions of the same library can break each other. The template avoids that:

- **`.Addin`** is a tiny COM-visible shim. It is all that lands in Inventor's default load
  context, together with the `BasAutomation.Inventor.Loader` DLL.
- The shim loads **`.Implementation`** and everything it depends on (your projects, NuGet
  packages, the `BasAutomation.*` libraries) from a `runtime` folder into the add-in's own
  `AssemblyLoadContext`.

A build puts the add-in where Inventor finds it, as an Autodesk app bundle:

```
C:\ProgramData\Autodesk\ApplicationPlugins\Contoso.Widgets\
├── PackageContents.xml          Which Contents folder Inventor loads, per version
└── Contents\
    ├── 2024\ 2025\ 2026\ 2027\  The shim + its .addin manifest
    └── common\
        ├── net8\runtime\        The add-in and its dependencies, for Inventor 2024-2026
        └── net10\runtime\       The same for Inventor 2027
```

## Build, run, debug

You need Autodesk Inventor installed: the projects reference the Inventor interop from
`C:\Program Files\Autodesk\Inventor <version>\Bin\Public Assemblies`.

```
dotnet build Contoso.Widgets.sln -c Debug -p:InventorVersion=2026
dotnet test src/Contoso.Widgets.Core.Tests -p:InventorVersion=2026
```

- **`InventorVersion`** is 2024, 2025, 2026 (the default, set in `Directory.Build.props`) or
  2027. 2027 builds for .NET 10 and needs the .NET 10 SDK. Visual Studio builds for the
  default in `Directory.Build.props`; change it there to build for another version.
- **Every build deploys** to `ApplicationPlugins` (above). Close Inventor first: it locks the
  DLLs. Add `-p:DevDeployBundle=false` to only compile.
- **Debug in Inventor:** set `.Addin` as the startup project, pick the launch profile of the
  Inventor you build for and press F5. Inventor starts under the debugger, so breakpoints in
  your commands are hit. The profile only chooses which Inventor starts.
- **Try Inventor code without restarting Inventor:** put the call in `ConsoleApp/Program.cs`
  and run it against the Inventor you have open.
- **Work on the UI without Inventor:** run `Executable`. It shows the same window on the
  design-time stand-ins from `.UI/Design/`:

  <img src="docs/images/shell-window.png" alt="The shell window in the Executable project" width="470">
- **Integration tests** connect to the running Inventor, create their own documents and close
  only those.
- **Settings and logs** live in `%APPDATA%\Contoso.Widgets\`: `settings.json` and `logs\`.

The build output is nested quite deep. Keep the project in a short path such as `C:\src\`,
or enable Windows long paths, otherwise you can hit the 260-character path limit.

## Installer

`build-msi.ps1` builds the add-in for every Inventor version and packs it into one MSI in
`output\`. It needs the WiX CLI:

```
dotnet tool install --global wix
wix extension add --global WixToolset.UI.wixext
.\build-msi.ps1 -Version 1.0.0
```

The MSI installs for all users, into the same `C:\ProgramData\Autodesk\ApplicationPlugins\`
bundle that a local build deploys to. `-InventorVersions 2026,2027` builds only those versions;
the others get no files in the MSI. The MSI is not signed, and `installer/license.rtf` is a
placeholder licence text to replace with your own.

## Updating the libraries

The submodule stays on the commit you added until you move it:

```
git submodule update --remote Inventor
git commit -am "Update BasAutomation.Inventor"
```

## Working on the template

This repo is itself a working add-in called `MyAddin`. To build it, put the libraries in
`Inventor\` the same way:
`git clone https://github.com/Bas-Automation-Services/BasAutomation.Inventor Inventor`.

Creating a project replaces `MyAddin` with your name everywhere, including inside file names.
That is why the placeholder is a word that appears nowhere else. Don't use it inside class
names (`MyAddinCommand` would become `Contoso.WidgetsCommand`).

To test a change, create an add-in from the template the way the steps above do, and build it
for every Inventor version:

```
.\build\Test-Template.ps1 -InventorVersions 2024,2025,2026,2027
```

## Made by Bas Automation Services

This template is how [Bas Automation Services](https://basautomationservices.com) starts its own
[Inventor add-ins](https://basautomationservices.com/products/). Need a custom add-in, or help with
your own? [Get in touch](https://basautomationservices.com/contact/).

More: [other open-source projects](https://basautomationservices.com/open-source/) ·
[articles on the Inventor API](https://basautomationservices.com/blog/) ·
[LinkedIn](https://www.linkedin.com/company/105529093/)

## Licence

MIT, see [LICENSE](LICENSE).
