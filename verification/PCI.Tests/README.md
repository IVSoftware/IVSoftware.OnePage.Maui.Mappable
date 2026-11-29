# Prisma PCI adapter checks

Gabriel's focused MSTest bench compiles the production `OPMappable.cs` unchanged
against MAUI Controls 10.0.110's platform-neutral .NET 10 target and references the
sibling Portable.Mappable source project. Keep the two checkouts in their current
sibling arrangement. The shared resolver is process-wide, so this assembly runs
without parallelization.

The original five checks cover both construction directions, one retained owner/XOP,
unclaimed CallerMemberName arguments, real native MAUI property notifications,
origin claiming and echo termination, exact forwarded sender/argument identity,
idempotent attachment, rejection of a foreign owner, and independent application
BindingContext. Native and PCI subscribers are both observed.

## Nemesis two-property round trip

`Nemesis/Nemesis_OnePageTestPCIImpl.cs` defines `IOnePageTestPCI` and its portable
`OnePageTestPCIImpl`. The Count property retains the author's bvp setter shape.
BackgroundColor is a signed 32-bit ARGB value carried in `nint`, a fixture-specific
convention that is independent of native color types.

`Nemesis/Nemesis_OnePageTestPCI.cs` inherits the production `OPMappable`. Count has
independent MAUI BindableProperty storage. An explicit contract property adapts the
inherited MAUI Color property to numeric ARGB. Neither getter simply returns the
portable peer's stored value. Component-specific notification overrides apply
values and suppress the corresponding projected echo; the production PCI layer
continues to own notification claiming and forwarding.

`Nemesis_TwoWayPropertyTests` captures explicit state and ordered notification
snapshots across portable Count/color assignments, native Count/color assignments,
an explicit platform-contract color assignment, and unchanged-value assignments.
It asserts actual native color channels and translucent alpha, five native property
events, five events at each PCI endpoint, exact sender/argument identity, one shared
owner/XOP, and retained application BindingContext.

The existing baseline class and production implementations are unchanged by this
increment. The bench appears in the developer-facing Mappable solution. Open
`verification/PCI.slnf` to build only this verification project and its portable
dependency; the MAUI library/demo projects are intentionally excluded from that
filter and its test count.

The controls have no native handlers. Passing these checks does not establish an
Android/iOS native UI, dispatcher, binding expression, rendering, or deployment
result. No Original-generation source is imported. This is a focused adapter
bench, not completion of the previously proposed native MAUI bench.

The canonical contract is
[First Principles: Prisma PCI](<D:/Codex/IVSoftware/Quatch/Gabriel.Reference/FIRST-PRINCIPLES.md#invariant---prisma-property-changed-interop-pci>).

From the Maui.Mappable repository root, restore only installed packages using the
existing invocation-only empty-source configuration:

```powershell
dotnet restore ./verification/PCI.Tests/PCI.Tests.csproj --configfile ../IVSoftware.OnePage.Portable.Mappable/verification/NuGet.WinForms.Offline.Config /p:NuGetAudit=false
```

Stop on any failed command or package provenance/content-hash conflict. Verify the
installed packages against canonical nuget.org signatures, hashes and extracted
contents before building. Never fetch or substitute missing packages automatically.

```powershell
dotnet build ./verification/PCI.slnf --no-restore -c Debug /p:SignAssembly=false /p:GeneratePackageOnBuild=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
```

After a successful build, run the direct executable; do not use a socket runner:

```powershell
./verification/PCI.Tests/bin/Debug/net10.0/PCI.Tests.exe --report-trx --report-trx-filename pci.trx --results-directory ./verification/PCI.Tests/TestResults --timeout 45s
```

November 28, 2026, ASTRALIS: all five checks passed, zero failures or skips.
Offline restore used the existing `C:/Users/tgreg/.nuget/packages` and Visual Studio
installed-package roots. All 49 packages in this test graph passed canonical
nuget.org metadata, signature, archive-hash and extracted-file verification. Offline
signature verification does not establish current certificate revocation status.
The Android Debug library build succeeded with two existing nullable warnings in
the portable resolver. Device deployment/startup and iOS were not verified.

November 28 follow-up, ASTRALIS: the filtered verification solution built
successfully with the same two portable resolver warnings. The direct executable
passed all six checks: five unchanged baseline checks and one Nemesis two-property
scenario, zero failures/skips. Evidence: `TestResults/pci-two-way.trx`. All 49
installed packages were reverified against nuget.org metadata, signatures, hashes
and extracted files before this build. No dependencies or package sources changed;
no application deployment or launch was part of this test-only increment.
