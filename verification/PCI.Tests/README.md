# Prisma PCI adapter checks

Gabriel's focused MSTest bench compiles the current internal `OPTMappableView.cs` unchanged
against MAUI Controls 10.0.110's platform-neutral .NET 10 target and references the
sibling Portable.Mappable source project. Keep the two checkouts in their current
sibling arrangement. The shared resolver is process-wide, so this assembly runs
without parallelization.

The bench also links the prototype's `AuthorityINPC` enum and declares the same
installed AuthorityEpochProvider 1.0.3 used by the MAUI library's resolved graph.
A verification-only `OPMappable` type alias keeps the preexisting baseline source
and its assertions unchanged while exercising the renamed internal prototype.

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

`Nemesis/Nemesis_OnePageTestPCI.cs` inherits the internal `OPTMappableView` through
that verification alias. The internal fixture is selected explicitly through the
maintained PreviewType hook during pair construction. Count has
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

## November 29 dependent-property regression

`Nemesis_DependentPropertyTests.CountHandlerChangesBackgroundColorOnceInBothDirections`
adds two data rows. A platform PCI Count handler changes BackgroundColor before
Count dispatch returns: portable-start Count changes native color; native-start
Count changes portable color. Both native and PCI observers record every Count
and BackgroundColor notification. The test requires one native event and one
event at each PCI endpoint per property, matching values, synchronous dependent
delivery, preserved notification origins/senders/argument identity, and silent
same-value assignments. Existing snapshots and baseline assertions are preserved.

ASTRALIS, November 29: filtered Debug solution build passed. All 50 installed
packages passed canonical nuget.org source/signature/hash/extracted-file checks;
restore used the existing empty-source configuration. No package store, source,
production implementation, or portable-library source was changed.

The direct executable ran eight cases: four passed and four failed. Both new rows
reach the notification-count assertion; dependent color PCI is delivered inside
the Count handler and both PCI endpoints report one event for each property.

| Count initiation | Native Count | Native BackgroundColor | Each PCI endpoint, Count/color |
| --- | --- | --- | --- |
| Portable | 2 (expected 1) | 1 | 1 / 1 |
| Native | 1 | 2 (expected 1) | 1 / 1 |

The duplicate occurs when portable projection changes a native BindableProperty,
then the prototype's New-authority path calls `base.OnPropertyChanged` for that
same property. The existing two-property round-trip test also fails its native
event count; the unchanged baseline reports a duplicate logical notification
after same-peer reaffirmation. Expectations remain strict and no tests are skipped.
Evidence: `TestResults/pci-dependent-properties-current.trx`.

This increment adds regression coverage and test-harness wiring only. Native
handlers, application deployment/startup, Android and iOS remain unverified.

## November 29 rerun after native projection correction

The applied OnPropertyChanged correction leaves portable-origin native notification
to the fixture's actual value projection. An identical duplicate copy of
OnBaseClassPropertyChanged caused CS0111 on build attempt 1; removing that duplicate
was the only source correction made during this rerun. Build attempt 2 passed with
zero warnings and zero errors, using the existing installed dependency graph.

Direct executable result: seven passed, one failed, zero skipped. Both
CountHandlerChangesBackgroundColorOnceInBothDirections rows pass, including their
one-native/one-PCI-per-endpoint assertions for both properties, synchronous color
delivery inside the Count handler, origin and sender/argument identity, and silent
equal-value assignments. The existing two-property round-trip test passes too.

The remaining unchanged baseline failure is
NativeAndPortableChangesCrossOnceWithoutEcho: same-peer reaffirmation results in
two logical notifications instead of one. The prototype's PortableContext setter
adds another portable PropertyChanged subscription when the explicit peer setter
reassigns that same owner. This rerun did not change attachment behavior or tests.

Evidence: `TestResults/pci-native-projection-fix.trx` and
`TestResults/pci-native-projection-fix.log`. This is handler-free managed MAUI
verification; no application deployment or launch was performed.
