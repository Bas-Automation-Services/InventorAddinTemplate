---
name: try-in-inventor
description: Check Inventor code from this add-in against a running Inventor - through the ConsoleApp project or the integration tests - without loading the add-in or restarting Inventor. Use after writing or changing code in the .Inventor project, when the user asks to test, run or try something in Inventor, or to debug what the Inventor API returns.
---

# Try code in a running Inventor

Two ways to run `.Inventor` code against Inventor without restarting it. Both attach to the
Inventor that is already running (`InventorClient.Connect()`); neither loads the add-in.

## First: ask

This runs in the user's own Inventor session. **Ask before every run**, and say what it will
do: which documents it opens, creates or changes. Ask the user to save their work first.
If Inventor isn't running, ask the user to start it; don't start it yourself.

## Option 1: ConsoleApp (quick look)

For "what does the API return here?" and trying a `.Inventor` class on the user's open
document. `src/ConsoleApp/Program.cs` connects, then runs whatever is in `Main`:

```csharp
InventorClient.Connect();
var result = new ThingService().DoIt();
Console.WriteLine(result);
```

1. Replace the body of `Main` after `Connect()` with the call you want to try. Print what you
   need to see.
2. Ask the user to open the right document in Inventor.
3. Run it:
   ```
   dotnet run --project src/ConsoleApp --property:InventorVersion=2026
   ```
4. Read the output. Put `Program.cs` back the way it was, or leave the sample for the user if
   they asked for it.

`ConsoleApp` runs out of process: calls are slower than inside Inventor, and it can't use
anything that needs the add-in (its services, the ribbon). Construct the `.Inventor` class
directly.

## Option 2: integration tests (repeatable)

For behaviour that should keep working. Tests live in `src/MyAddin.Inventor.IntegrationTests/Tests/`,
derive from `InventorTestBase` and create their own documents
(`_app.Documents.Add(...)`), see `ActiveDocumentReaderTests.cs`. Test files go in
`TestDataPath` (a temp folder, deleted afterwards). After each test, the base class closes the
documents the test opened, without saving; documents that were open before stay open.

```
dotnet test src/MyAddin.Inventor.IntegrationTests -p:InventorVersion=2026 --filter "FullyQualifiedName~ThingServiceTests"
```

Always run with `--filter` on the tests you mean; don't run the whole suite unasked.

## Inventor version

Build with the `InventorVersion` of the Inventor that is running, so the code compiles against
the API it actually has. Ask the user which version is open if you don't know.

## Reporting

Say what ran, against which document, and what came back. If you couldn't run it (no Inventor,
the user said no), say the Inventor part is unchecked.
