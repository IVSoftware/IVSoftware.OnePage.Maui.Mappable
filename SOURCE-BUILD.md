# Independent OnePage source selection

The settings owner is `D:\Codex\IVSoftware\OnePage (Prisma)\OnePage.Source.prop`,
outside the repositories. It is visible under `OnePage.Source.Settings` in the
checkpoint and MAUI Mappable solutions. Keep this required file beside the
sibling repository checkouts when reproducing the workspace on another machine.
The historical `OnePage.Source.props` inside Maui.Mappable forwards to it and
contains no independent settings.

## Three switches

All switches default to false. Edit the values in the shared file:

```xml
<OPDebugWithInterfaceSource Condition="'$(OPDebugWithInterfaceSource)' == ''">false</OPDebugWithInterfaceSource>
<OPDebugWithPortableMappableSource Condition="'$(OPDebugWithPortableMappableSource)' == ''">false</OPDebugWithPortableMappableSource>
<OPDebugWithMauiMappableSource Condition="'$(OPDebugWithMauiMappableSource)' == ''">false</OPDebugWithMauiMappableSource>
```

Each switch selects only its own repository. It never enables another switch.
Source references require Configuration=Debug AND the corresponding switch=true.
Debug alone uses packages for these three dependencies. Release uses packages
regardless of switch values. These are MSBuild properties, not C# symbols.
The old coupled `OPDebugWithMappableSource` property is retired.

All 38 main project files explicitly import the shared file, without a solution
identity condition, so IDE, solution and standalone project evaluation use the
same selection. Test projects and verification harnesses are explicitly excluded.

Every existing direct dependency on Interface, Portable Mappable or MAUI Mappable
has an exclusive PackageReference/ProjectReference pair. Existing package versions
are preserved. Former source-only consumers use these published package defaults:

| Repository | Published fallback |
|---|---|
| Portable.Interface | 1.0.0-beta.5 |
| Portable.Mappable | 1.0.0-beta.3 |
| Maui.Mappable | 1.0.0-beta.0 |

Other dependencies retain their existing references. Repositories without an
adopted published package remain source dependencies. No source copies, package
repacks, automatic restores or source-availability fallbacks are introduced.

After publishing a core package, deliberately adopt its version in the consumers,
then set its switch=false to return to packages. The switch does not update pinned
package versions or publish packages. A package's transitive dependencies remain
those of the published artifact; the switch controls authored project references,
not the internals of immutable published packages. Consumers that inherit a core contract
through another dependency also get a conditional direct source override for that
contract. When its switch is false, their original transitive package behavior
remains in place. No extra package-version pin is added for these overrides.

## Extending the mechanism

Use one switch per repository. For a newly published repository, add a default-false
property here and corresponding exclusive reference pairs to its direct consumers.
Keep the Debug gate on source references and preserve deliberate package versions.
Do not couple switches, key them to solution names or add compilation symbols.

## Build order and verification

Commit.All.Repos uses explicit solution build dependencies:
Interface -> Portable Mappable -> platform Mappables -> Portable Clickables ->
platform Clickables -> remaining libraries and demos. These order source builds;
they do not substitute source assemblies for a selected package. Individual
project builds follow their evaluated ProjectReference graph.

This increment stops after reference evaluation. It does not assert BOK, IDE
IntelliSense acceptance, or Android/iOS/Windows runtime behavior. All eight Debug
selections may be evaluated without building; API compatibility fixes across those
combinations remain outside scope. Missing selected source paths are failures;
there is no silent package fallback.

Evaluation evidence and scripts are under
`../Commit.All.Repos/verification/source-switches-20261216/`.
