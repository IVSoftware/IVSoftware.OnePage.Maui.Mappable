# MAUI Mappable prepublication verification — December 13, 2026

The standalone IVSoftware.OnePage.Maui.Mappable.sln compiles on ASTRALIS.
Windows Debug: zero warnings, zero errors. The included
IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests project passes all 12 managed cases,
with zero failures or skips.

## Ownership and retirement

The maintainer confirmed the original PCI.Tests bench was agent-authored, not
handwritten, and assigned ongoing ownership to Nemesis. The project folder,
project file, assembly, solution entry and focused filter were renamed accordingly.
Current scope is recorded in that project's AGENTS.md and source watermarks.

The initial migrated legacy bench compiled, but seven of its twelve cases failed.
That bench exercised an old composed PCI prototype. The only checked-in callers
found were its two fixtures; canonical opmaui uses Extensions.cs instead.

At the maintainer's direction, before the first MAUI package publication, these
five prototype sources were retired from the library:
- MauiPropertyChangedInterop.cs
- IMauiPropertyChangedInterop.cs
- Enums/AuthorityINPC.cs
- Util/AuthorityDictionary.cs
- Util/PropertyChangeNotification.cs

The five sources and eleven old bench sources are preserved as text in
archive/composed-pci-20261213. All 16 hashes match preservation.json. The old
project declaration, README, failing log and TRX remain available. The original
assertions and embedded snapshots were verified unchanged before archival.
The old 5/12 result is historical evidence, not part of the active test count.

## Canonical verification

The active bench expands the actual opportable and opmaui snippets for both
ContentView and Button. Native boilerplate remains the literal template expansion;
component-specific Count/numeric-ARGB behavior lives in separate owned partials.
The portable input was verified byte-identical to the snippet in the published
Portable.Mappable 1.0.0-beta.3 package. The tests link the actual Extensions.cs.

Four construction cases, two value round trips, four dependent-update cases and
two foreign-peer rejection cases all pass. The cases observe:
- One retained portable/native pair, identical XOP/XBA, and app BindingContext.
- Model ancestry independent of a native visual parent.
- Independent real native Count/color storage and portable/native convergence.
- Native color channels, explicit contract writes and silent equal assignments.
- Synchronous dependent color completion during Count callbacks.
- Distinct per-property authorities and normal final settlement.
- Both original pairs preserved after a rejected foreign attachment.

The bench consumes the actual published Portable.Mappable 1.0.0-beta.3 and
Interface 1.0.0-beta.0 packages. A source/archive/content-hash verification passed
for all 53 installed packages in its graph. No maintained dependency project or
transcribed dependency implementation is substituted.

This is handler-free managed MAUI verification. It does not establish native
Android/iOS UI, rendering, physical input or app deployment/startup.

## Signed Release package

Visual Studio's full .NET Framework MSBuild successfully built and packed the
library for all four declared platforms with the existing PFX signing policy:
- lib/net10.0-android36.0
- lib/net10.0-ios26.0
- lib/net10.0-maccatalyst26.0
- lib/net10.0-windows10.0.19041

All four DLLs have the strong-name signed flag and public key token
BECF53B24B0B41EB. PE metadata inspection confirmed every retired type is absent,
while the canonical Extensions implementation remains in each assembly.

Package:
IVSoftware.OnePage.Maui.Mappable/bin/Release/IVSoftware.OnePage.Maui.Mappable.1.0.0-beta.0.nupkg

SHA256:
C66FFFE03FD3084F610039114EBD10B9A52FC32D03002566268749664B48F522

The packaged AGENT.README.md, RELEASE-NOTES.md and snippets/opmaui.snippet exactly
match their current source files. There is one canonical MAUI snippet and no
opplatform. Test assemblies and archived prototype sources are not packaged.

The stale Debug NuGet was preserved under its .nupkg.pre-retirement suffix.
Use the refreshed Release archive for publication.

The first signed packaging attempt used dotnet MSBuild, which rejected PFX signing.
No signing policy or key was changed. The successful replacement used:
C:/Program Files/Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe

~~~powershell
& 'C:/Program Files/Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe' './IVSoftware.OnePage.Maui.Mappable/IVSoftware.OnePage.Maui.Mappable.csproj' '/t:Build;Pack' /p:Configuration=Release /p:GeneratePackageOnBuild=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors= /p:UseSharedCompilation=false /m:1 /nr:false
~~~

Preserve this Release signing policy. Routine unsigned Debug verification is a
separate operation. No signing key was copied, exported or packaged.

All four library targets compiled; native application execution was not tested.
No new app launch was performed because this ticket's stopping point was
prepublication compilation/verification. The published Portable.Mappable and
Interface packages and the separately frozen handwritten tests were untouched.
No Git state, GitHub remote or NuGet publication was changed.

## Evidence and developer handoff

Logs under results/standalone-pci-20261213 include:
- build-1 through build-7: the bounded compilation recovery and final clean build.
- pci.log and pci-20261213.trx: the superseded 5/12 legacy result.
- canonical-pci-final.log and canonical-pci-final.trx: current 12/12 result.
- package-verification.log: 53 canonical installed package archives.
- release-pack.log: dotnet/PFX toolchain failure.
- release-pack-vs-msbuild.log: successful signed four-platform build/package.

Proposed commit for IVSoftware.OnePage.Maui.Mappable:

~~~text
refactor(maui-mappable): retire composed PCI prototype and verify canonical laterals
~~~
