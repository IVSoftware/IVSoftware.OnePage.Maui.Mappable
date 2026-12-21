## OnePage source debugging handoff

The Mappable solution now selects maintained source dependencies through persistent, solution-scoped MSBuild settings.

- Settings: `OnePage.Source.props`, beside `IVSoftware.OnePage.Maui.Mappable.sln` and visible under `OnePage.Source.Settings`.
- Current selection: `OPDebugWithInterfaceSource=true`, `OPDebugWithMappableSource=false`.
- Either flag selects the compatible Interface, Portable.Mappable, and Maui.Mappable source chain.
- Participating projects import the settings only when `SolutionName` is `IVSoftware.OnePage.Maui.Mappable`.
- Other solution identities retain their existing package references.
- Interface, Portable.NavSearchBar, the maintained Maui.Prisma umbrella, and Maui.NavSearchBar are included in the solution source projects.
- `OnePageUseSource` is retired. Selection is independent of Debug/Release and requires no environment variable.

### Earlier Mappable verification

- Windows Debug BOK: **0 errors, 12 warnings**.
- Live Visual Studio acceptance: **no IntelliSense errors on the deck’s DKL declaration**.
- Stopped before deployment or launch.

### DeckHost advanced demo source selection — December 15, 2026

`IVSoftware.OnePage.Maui.DeckHost.Demo` shares this solution's settings. Its maintained MAUI umbrella and NavSearchBar dependencies select project references for Interface and Mappable whenever either source flag is true. Other solution identities retain their existing package references and versions.

The checkout layout uses sibling repositories beneath `D:\Codex\IVSoftware\OnePage (Prisma)`. DeckHost remains in `IVSoftware.OnePage.Maui.Deck`; the umbrella remains in `IVSoftware.OnePage.Maui.Prisma`. No project is copied or relocated.

For direct project CLI builds, pass `/p:SolutionName=IVSoftware.OnePage.Maui.Mappable` to restore and build so the same persistent settings apply. Visual Studio supplies that identity when this solution is open. Source selection is independent of the selected startup project.

Verified on Astralis:

- Offline restore succeeded for all 14 projects in the DeckHost dependency chain. Every dependency project is present in the Mappable solution.
- Interface, Portable.Mappable, and Maui.Mappable resolve to maintained source projects, with no parallel package references for those identities in the restored graph.
- All 150 remaining installed package archives matched nuget.org provenance metadata and restored content hashes.
- Windows Debug BOK on the first attempt: **0 errors, 10 warnings**. Strong-name signing was disabled for this verification build; warnings remained visible.
- The copied Interface, both Mappable, MAUI umbrella, and MAUI NavSearchBar assemblies matched the maintained build outputs by SHA-256.
- RTS on the first attempt: the unpackaged Windows DeckHost Demo launched, displayed Home, and had a visible responsive window. The app was left running.
- Evaluating the new participants under the standalone Deck solution identity retained their prior package references and versions.
- Android and iOS were not built or run. Existing target frameworks and platform implementation code were preserved. Live Visual Studio IntelliSense was not rechecked in this increment.

Evidence: [source graph and canonical package verification](<C:/Users/tgreg/.codex/visualizations/2026/12/15/01a279b5-2267-79a1-b6af-65b08793532e/deckhost-source/source-provenance.json>), [build log](<C:/Users/tgreg/.codex/visualizations/2026/12/15/01a279b5-2267-79a1-b6af-65b08793532e/deckhost-source/build.log>), [startup record](<C:/Users/tgreg/.codex/visualizations/2026/12/15/01a279b5-2267-79a1-b6af-65b08793532e/deckhost-source/startup.json>), and [startup screenshot](<C:/Users/tgreg/.codex/visualizations/2026/12/15/01a279b5-2267-79a1-b6af-65b08793532e/deckhost-source/startup.png>).


### Dedicated clickable-stack workshop — December 15, 2026

`IVSoftware.OnePage.Maui.OPClickableStack.Demo` is included under `OnePage.Demo.Sources`. This is the focused workshop with a vertical modal stack, horizontal command stack, and demo buttons for cycling their presets, plus click/status feedback.

Its `.csproj` imports the existing `OnePage.Source.props` only for the Mappable solution identity. Conditional package/project references select maintained MAUI Mappable and Interface sources when either existing source flag is enabled. Its existing Portable Mappable project reference remains in place. No new settings file or source flag was introduced.

The original Clickables solution retains the demo's prior reference selection. Direct project restore/build commands use `/p:SolutionName=IVSoftware.OnePage.Maui.Mappable`, as above. The checkout remains in its original sibling `IVSoftware.OnePage.Maui.Clickables` repository.

Verified on Astralis:

- Offline restore and source graph checks passed: all 10 projects in this demo's dependency chain are present in the Mappable solution, and Interface plus both Mappable libraries resolve to maintained projects.
- All 151 remaining installed packages matched nuget.org provenance metadata and restored content hashes.
- Windows Debug BOK: **0 errors, 7 warnings**. Debug strong-name signing was disabled for verification; warnings remained visible.
- Windows RTS: the dedicated clickable-stack app launched with a visible responsive window and was left running.
- Runtime limitation: the initial screen currently displays no stack buttons. Existing local diagnostics show two configured button nodes but zero buttons in the portable stack projection. Clickable behavior is not verified; this increment did not modify that preexisting library work.
- Preserved the new project GUID assigned by the live solution; its dependency paths, configuration entries, and solution-folder membership remain intact.
- Android and iOS were not built or run. Target frameworks, platform implementation, and application behavior were preserved. Live Visual Studio IntelliSense was not rechecked.

Evidence: [source graph](<C:/Users/tgreg/.codex/visualizations/2026/12/15/01a279b5-2267-79a1-b6af-65b08793532e/clickablestack-source/source-provenance.json>), [build log](<C:/Users/tgreg/.codex/visualizations/2026/12/15/01a279b5-2267-79a1-b6af-65b08793532e/clickablestack-source/build.log>), [startup record](<C:/Users/tgreg/.codex/visualizations/2026/12/15/01a279b5-2267-79a1-b6af-65b08793532e/clickablestack-source/startup.json>), and [startup screenshot](<C:/Users/tgreg/.codex/visualizations/2026/12/15/01a279b5-2267-79a1-b6af-65b08793532e/clickablestack-source/startup.png>).
