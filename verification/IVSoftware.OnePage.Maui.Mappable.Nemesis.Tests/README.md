# OnePage MAUI Mappable — Nemesis verification

Project: IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests.
The maintainer confirmed the old bench was agent-authored and assigned ownership
to Nemesis on December 13, 2026. AGENTS.md records that scope.

## Current subject

The unpublished composed PCI prototype was retired at the maintainer's direction.
Its five production sources and eleven original bench sources are preserved as
text, with hashes, in ../archive/composed-pci-20261213. The old assertions and
snapshots were not rewritten to make them pass.

The active fixtures expand the actual canonical opportable and opmaui snippets
for a ContentView and a Button. Native boilerplate is unchanged after literal
expansion. Nemesis_CanonicalValues.cs supplies application-owned partials and a
declared two-way Count/numeric-ARGB contract. The tests link the real production
Extensions.cs and consume the published Portable.Mappable 1.0.0-beta.3 and
Interface 1.0.0-beta.0 packages. No dependency implementation is transcribed.

## Cases

Twelve managed cases cover:
- Both public construction directions for both controls, one retained peer/XOP/XBA,
  independent application BindingContext and XML ancestry without a native parent.
- Portable/native Count and ARGB round trips, real native color channels and storage,
  explicit platform-contract writes and silence on unchanged assignments.
- Dependent color changes during Count callbacks, synchronous completion,
  separate per-property authority providers and normal final settlement.
- Rejection of foreign peers with both original pairs preserved.

Raw BCL notifications and shared authority belong to this canonical path. The old
prototype's marker-type and private-authority traces remain archived; they do not
define the new fixtures' expected results.

All cases are handler-free managed MAUI checks. Passing them does not establish
native Android/iOS handlers, rendering, UI binding expressions or application RTS.

## Verification

From the Maui.Mappable repository root, restore installed dependencies only:

~~~powershell
dotnet restore IVSoftware.OnePage.Maui.Mappable.sln --configfile verification/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests/NuGet.Offline.Config /p:SignAssembly=false /p:GeneratePackageOnBuild=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
dotnet build IVSoftware.OnePage.Maui.Mappable.sln --no-restore -c Debug /p:TargetFrameworks=net10.0-windows10.0.19041.0 /p:SignAssembly=false /p:GeneratePackageOnBuild=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
./verification/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests/bin/Debug/net10.0/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests.exe --report-trx --results-directory verification/results/standalone-pci-20261213 --timeout 45s
~~~

The developer-facing solution includes the Nemesis project. Nemesis.PCI.slnf is
the focused filter. Stop on missing or noncanonical dependencies; do not fetch or
substitute them automatically. Use the direct executable runner.

The first canonical run passed 12/12 cases, with no failures or skips.
The superseded composed-helper run passed 5/12 and is retained as historical
evidence. Current logs and TRX files are under
../results/standalone-pci-20261213.


Final Windows Debug verification: zero warnings/errors and 12/12 passing cases.
Signed Release packaging succeeded for all four library targets; see
../MAUI-MAPPABLE-PREPUBLICATION-20261213.md for artifact and scope details.
