---
name: add-command
description: Add a ribbon button (command) to this Inventor add-in the project's way - interface and models in .Core, Inventor code in .Inventor, a command in .Implementation, tests. Use when the user asks for a new button, command, ribbon action or tool in Inventor.
---

# Add a ribbon command

The sample **Document info** command is the reference: `DocumentInfoCommand.cs`,
`IActiveDocumentReader.cs`, `ActiveDocumentReader.cs`. Read those first and copy their shape.
Below, `Thing` stands for the feature's name.

## 1. Decide what goes where

Before writing code, split the feature:

- **What it knows** (the data, the decisions, formatting, validation): `.Core`. No Inventor.
- **What it reads or changes in Inventor**: one interface in `.Core`, implemented in `.Inventor`.
- **When it runs** (button, enabled state, showing the result): the command in `.Implementation`.

If the feature has no Inventor-free logic at all, the `.Core` part is only the interface and
the models it returns. That's fine.

## 2. `.Core`: interface and models

`src/MyAddin.Core/<Area>/IThingService.cs` and the records it uses. Inventor values become
plain types: `double` in the API's units (cm, kg, rad; say so in the name or doc comment),
strings, your own enums. Put the logic on the models or in a plain class, so it can be tested.

## 3. `.Inventor`: the implementation

`src/MyAddin.Inventor/<Area>/ThingService.cs` implements the interface with the Inventor API.

- Act on `InventorClient.GetActiveEditDocument()` (or `GetActiveEditDocument<PartDocument>()`
  / `TryGetActiveEditDocument<T>()`), checking the document type first.
- Changes to the model: `InventorTransaction.Wrap(() => { ... }, doc, "Thing")`, one undo step.
- Check every API member you use against the interop or the API reference. Don't guess.

Register it in `src/MyAddin.Inventor/ServiceCollectionExtensions.cs`:

```csharp
services.AddSingleton<IThingService, ThingService>();
```

A singleton is right as long as the class keeps no COM objects in fields.

## 4. `.Implementation`: the command

`src/MyAddin.Implementation/Commands/ThingCommand.cs`, two classes in one file:

```csharp
public class ThingCommandDefinition : CommandDefinition
{
    public ThingCommandDefinition()
    {
        RibbonLocations.Add(new RibbonLocation(RibbonEnvironment.Part, CommonRibbonElements.SampleTab, CommonRibbonElements.SamplePanel));
        Command = new ThingCommand();
    }

    public override IInventorButtonCommand Command { get; }
}

public class ThingCommand : ServiceAwareButtonCommandBase
{
    public override void Execute() => GetService<IThingService>().DoIt();

    public override bool CanExecute() => InventorClient.HasActiveDocument;

    public override string DisplayName => "Thing";

    public override Icon Icon => Properties.Resources._null;
}
```

- `Plugin.LoadCommandDefinitions()` picks up every `CommandDefinition` in the assembly; there is
  nothing to register.
- Add a `RibbonLocation` per environment the button belongs in (`Part`, `Assembly`, `Drawing`,
  ...). New tabs and panels go in `CommonRibbonElements.cs`; rename the sample ones when the
  user names them.
- Override `Description` and `ToolTip` with a sentence when the name doesn't explain itself.
- `InternalName` defaults to the class's full name. Once the add-in has shipped, don't rename the
  command class: users' ribbon customisations hang on that id. Override `InternalName` with the
  old value if a rename is needed.
- Icon: `_null` is a placeholder that shows "NULL" on the ribbon. For a real one, add a
  multi-size `.ico` (at least 16 and 32 px) under `src/MyAddin.Implementation/Resources/`, add it to
  `Properties/Resources.resx` and a property to `Resources.Designer.cs`, like `DocumentInfo`.
  The sample icons sit next to their `.svg` sources; copy one as a starting point.
- Don't catch exceptions just to log them: the ribbon logs anything `Execute()` throws. Do tell
  the user when nothing could be done (`MessageBox.Show`, or a page in the window).

## 5. Tests

- `.Core.Tests`: a test per rule in the `.Core` logic (`[Fact]` / `[Theory]`, see
  `DocumentSummaryTests.cs`).
- `.Inventor.IntegrationTests`: a test that creates its own document, runs the `.Inventor` class
  and checks the result (see `ActiveDocumentReaderTests.cs`). Running it needs a running Inventor
  and the user's OK: see the `try-in-inventor` skill.

## 6. Check

```
dotnet build MyAddin.sln -c Debug -p:InventorVersion=2026 -p:DevDeployBundle=false
dotnet test src/MyAddin.Core.Tests -p:InventorVersion=2026
```

Then offer to check the Inventor part with `try-in-inventor`. Tell the user how to see the
button: close Inventor, build without `DevDeployBundle=false`, start Inventor.
