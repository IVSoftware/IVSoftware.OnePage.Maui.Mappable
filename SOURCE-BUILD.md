# Persistent OnePage source selection

Edit OnePage.Source.props beside IVSoftware.OnePage.Maui.Mappable.sln. It is
also visible under OnePage.Source.Settings in Solution Explorer. The participating
project files import this saved file only when SolutionName is IVSoftware.OnePage.Maui.Mappable. Other solutions and standalone project contexts keep their original package references. Visual Studio design-time
evaluation and command-line builds read the same settings without environment
variables, custom configurations or C# compilation symbols.

```xml
<PropertyGroup>
  <OPDebugWithMappableSource>false</OPDebugWithMappableSource>
  <OPDebugWithInterfaceSource>true</OPDebugWithInterfaceSource>
</PropertyGroup>
```

Either source flag selects Portable.Mappable, Maui.Mappable and Portable.Interface source together. The two current source contracts require each other. OPDebugWithInterfaceSource therefore implies Mappable source, and OPDebugWithMappableSource includes its required Interface source. Today only OPDebugWithInterfaceSource is true.

The settings are independent of Debug and Release. Set both to false to retain
the original package references and versions. The current unguarded deck DKL
override requires the maintained Mappable contract; the older pinned package
does not support that override. Returning those source consumers to packages
therefore also requires adopting published packages with the matching APIs.

## Windows BOK

Allow Visual Studio to reload changed project/solution files, then restore.
Acceptance includes no IntelliSense error on OPDeckImpl.DKL in the deck source;
a successful command-line build alone does not establish that IDE result.

```powershell
dotnet build .\IVSoftware.OnePage.Maui.Mappable.Demo\IVSoftware.OnePage.Maui.Mappable.Demo.csproj -c Debug -f net10.0-windows10.0.19041.0 /p:SolutionName=IVSoftware.OnePage.Maui.Mappable /p:SignAssembly=false /p:GeneratePackageOnBuild=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
```

The direct-project command supplies only the solution identity; source flags remain saved in OnePage.Source.props. Visual Studio already supplies that identity when the solution is open.

Do not override TargetFrameworks across this graph: portable projects retain
netstandard2.0. This Windows verification does not establish Android or iOS
build/runtime behavior. Stop at BOK; do not deploy or launch the app.

## Required source checkout

Keep these repositories as siblings under OnePage (Prisma), with their existing
repository/project/project.csproj layout:

- IVSoftware.OnePage.Portable.Interface
- IVSoftware.OnePage.Portable.Mappable and IVSoftware.OnePage.Maui.Mappable
- IVSoftware.OnePage.Portable.Clickables and IVSoftware.OnePage.Maui.Clickables
- IVSoftware.OnePage.Portable.Views and IVSoftware.OnePage.Maui.Views
- IVSoftware.OnePage.Portable.Deck and IVSoftware.OnePage.Maui.Deck
- IVSoftware.OnePage.Portable.NavSearchBar
- IVSoftware.OnePage.Portable.Demo

The Mappable MAUI demo and these eleven libraries import the solution-owned
settings for the Mappable solution identity. That file is required when this solution selects the sibling-source checkout.
Existing project references remain in place. External support packages and the
separately pinned Nemesis package-verification bench retain their dependencies.
There is no automatic package fallback when selected source is missing.

Automatic package generation is disabled while either source flag is true.
Original package versions and project-wide signing policy are preserved.
OnePageUseSource is retired and no longer participates in reference selection.