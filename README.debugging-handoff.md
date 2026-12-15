## OnePage source debugging handoff

The Mappable solution now selects maintained source dependencies through persistent, solution-scoped MSBuild settings.

- Settings: `OnePage.Source.props`, beside `IVSoftware.OnePage.Maui.Mappable.sln` and visible under `OnePage.Source.Settings`.
- Current selection: `OPDebugWithInterfaceSource=true`, `OPDebugWithMappableSource=false`.
- Either flag selects the compatible Interface, Portable.Mappable, and Maui.Mappable source chain.
- Twelve participating projects import the settings only when `SolutionName` is `IVSoftware.OnePage.Maui.Mappable`.
- Other solution identities retain their existing package references.
- Interface and Portable.NavSearchBar were added to the solution’s source projects.
- `OnePageUseSource` is retired. Selection is independent of Debug/Release and requires no environment variable.

### Verification

- Windows Debug BOK: **0 errors, 12 warnings**.
- Live Visual Studio acceptance: **no IntelliSense errors on the deck’s DKL declaration**.
- Stopped before deployment or launch.