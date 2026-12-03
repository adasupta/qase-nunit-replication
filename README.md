# Qase.NUnit.Reporter not loaded with NUnit3TestAdapter 6.x

Intercom 215477147304747. Minimal repro: .NET 10, NUnit 5.0.0, Qase.NUnit.Reporter 2.0.0, mode `report` (local only, nothing is sent to Qase).

## Run

```sh
# Broken: adapter 6.3.1, no logs/ or build/qase-report in the output
dotnet test -p:AdapterVersion=6.3.1 -o out631

# Works: adapter 5.2.0
dotnet test -p:AdapterVersion=5.2.0 -o out520

# Fix: adapter 6.3.1 + NUnit.Extension.Qase/tools/Qase.NUnit.Reporter.addins
dotnet test -p:AdapterVersion=6.3.1 -p:WithFix=true -o out631fix
```

Run `rm -rf obj bin` between runs that change `AdapterVersion`.

## Results (macOS, .NET SDK 10.0.403)

| Run | Qase report |
|---|---|
| 6.3.1 | none |
| 5.2.0 | 1 result |
| 6.3.1 + fix | 1 result |
| 5.2.0 + fix | 1 result (no duplicate) |

## Cause

NUnit3TestAdapter 6.x embeds NUnit engine 3.21+. Its `ExtensionManager.FindExtensionAssemblies(Assembly)` no longer scans the engine's own directory for `.addins` files; it only searches `NUnit.Extension.*/**/tools/` directories, walking up from the engine's directory. The adapter does not call `FindExtensionAssemblies(string)`, so `Qase.NUnit.Reporter.addins` in the output folder is ignored.

## Proposed fix

Ship `NUnit.Extension.Qase/tools/Qase.NUnit.Reporter.addins` containing `../../Qase.NUnit.Reporter.dll` through `build/Qase.NUnit.Reporter.props`, and keep the existing `.addins` for older adapters. Linux and Windows are not tested yet.

`trace.runsettings` turns on NUnit's internal trace (`--settings trace.runsettings`).
