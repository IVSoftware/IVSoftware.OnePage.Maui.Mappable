# Nemesis-owned Prisma PCI adapter checks


## Current maintenance ownership — December 13, 2026

The maintainer confirmed that none of this project's code was handwritten and
assigned the whole IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests project to Nemesis. AGENTS.md records that scope;
every source file has a top-level Nemesis ownership watermark. The original
baseline and fixtures also carry class-level adoption remarks. Historical
receipts below retain their original descriptions and dates.

The compatibility repair preserves assertions, snapshots and test-method names.
The bench now consumes Portable.Mappable 1.0.0-beta.3 and Interface 1.0.0-beta.0
from canonical installed NuGet packages, with no maintained dependency project
references. Both fixtures forward XBA and DerivedOnePageInterface and implement
PlatformComponentCreated through MAUI's existing handler lifecycle; the checks
themselves remain handler-free.

The focused MSTest bench owns `Fixtures/OPTMappableView.cs` and
`Fixtures/OPTMappableButton.cs`, exercising the composed PCI implementer against
MAUI Controls 10.0.110's platform-neutral .NET 10 target. The production
`OPTMappableView.cs` retains only the maintainer's `opmaui` snippet pointer.
The bench consumes the published Portable.Mappable and Interface NuGets. The shared resolver is process-wide,
so this assembly runs without parallelization.

The bench links the production `IMauiPropertyChangedInterop`,
`MauiPropertyChangedInterop`, `PropertyChangeNotification`, `AuthorityINPC`, and
`AuthorityDictionary<T>` sources, and declares the same installed
AuthorityEpochProvider 1.0.3 used by the MAUI library's resolved graph.
A verification-only `OPMappable` alias selects the test-owned ContentView fixture.
The production OPMappableImpl is abstract; the verification-only `OPMappableImpl`
alias selects `Nemesis_TestMappableImpl`, a concrete subclass that delegates both
constructors to that production base without adding state or notification behavior.
These aliases preserve the existing test sources and their assertions unchanged.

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
values; the composed implementer's boundary-owned property epoch handles projected
native callbacks and publishes PCI once. The fixture has no projection echo guard.

`Nemesis_TwoWayPropertyTests` captures explicit state and ordered notification
snapshots across portable Count/color assignments, native Count/color assignments,
an explicit platform-contract color assignment, and unchanged-value assignments.
It asserts actual native color channels and translucent alpha, five native property
events, five events at each PCI endpoint, exact sender/argument identity, one shared
owner/XOP, and retained application BindingContext.

The existing baseline assertions and notification snapshots remain unchanged.
The bench appears in the developer-facing Mappable solution. Open
`verification/Nemesis.PCI.slnf` to build only this verification project and its portable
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
dotnet restore ./verification/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests.csproj --configfile ./verification/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests/NuGet.Offline.Config /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
```

Stop on any failed command or package provenance/content-hash conflict. Verify the
installed packages against canonical nuget.org signatures, hashes and extracted
contents before building. Never fetch or substitute missing packages automatically.

```powershell
dotnet build ./verification/Nemesis.PCI.slnf --no-restore -c Debug /p:SignAssembly=false /p:GeneratePackageOnBuild=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
```

After a successful build, run the direct executable; do not use a socket runner:

```powershell
./verification/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests/bin/Debug/net10.0/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests.exe --report-trx --report-trx-filename pci.trx --results-directory ./verification/IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests/TestResults --timeout 45s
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

## November 29 boundary authority and idempotent attachment

The approved prototype now acquires per-property authority at the portable-event,
native-event, and local CallerMemberName entry boundaries, before virtual value
projection. The existing AuthorityDictionary retains one provider per property;
each epoch retains the initiating sender/arguments plus native and PCI publication
flags. A projected native callback records delivery in the same epoch without
starting another virtual projection. The shared pipeline supplies the native
notification only if projection has not already supplied it, and marks PCI
publication before invoking its synchronous subscribers. The two PCI marker types
are unchanged. Different properties retain independent epochs.

Portable attachment now installs one named subscription and treats retaining the
same owner as idempotent. The fixture's own projection guard was removed so its
unchanged assertions exercise boundary suppression in the prototype itself.
No baseline assertions, expected traces, dependency versions or sources changed.

ASTRALIS, November 29: the filtered Debug solution build passed with zero warnings
and errors. The direct executable passed all eight cases, zero failed or skipped:
five baseline cases plus the two-property round trip and both dependent-property
directions. This includes same-peer reaffirmation, one native event and one PCI
event per endpoint for Count and BackgroundColor, synchronous dependent delivery,
exact forwarded origins/senders/argument identity, silent equal-value assignments,
and retained application BindingContext/XOP.

Evidence: `TestResults/pci-boundary-authority.trx` and
`TestResults/pci-boundary-authority.log`. The included verification project and
portable dependency are the build scope; application targets are excluded by the
solution filter. Native Android/iOS handlers and application RTS were not exercised.

## November 29 explicit winning-authority arbitration

The prototype now reads `authority.Authority` inside each checked-out scope to
govern dispatch and publication. A Native winner admits the native route to
projection and PCI processing; a New participant joins without starting that
projection again. A New winner admits the local/portable route; a native callback
records actual native delivery without taking over projection. Only the New
winner can request a missing native publication in the shared pipeline. The Native
winner already has native delivery and proceeds directly to PCI publication.

`IsZero()` initializes epoch payload only. It no longer selects the forwarding
route. `ProjectionStarted` prevents repeated projection by same-authority nested
participants; the native and PCI publication flags remain separate delivery facts.
Same-peer attachment remains idempotent. All existing assertions, snapshots,
fixtures, dependencies and package sources were preserved in this increment.

ASTRALIS, November 29: filtered Debug build passed with zero warnings/errors;
the direct executable passed all eight cases, zero failures/skips, including
both Count-handler-to-BackgroundColor directions and same-peer reaffirmation.
Evidence: `TestResults/pci-winning-authority.trx` and
`TestResults/pci-winning-authority.log`. This remains handler-free managed MAUI
verification; application RTS and native Android/iOS handlers were not exercised.

## November 29 participation pre-check

`DispatchPropertyChanged` now calls `HasRequestedAuthority(origin)` before checking
out the incoming token. The winning `Authority` still qualifies the Native/New
route; an already-active participant does not begin another virtual projection.
The initiating synchronous scope retains its token through projection and subscriber
execution. This replaces `ProjectionStarted`; that flag and its assignments were
removed. NativePublished and PciPublished remain separate delivery facts, since
active participation is not a record of completed publication. IsZero remains
limited to epoch-context initialization.

Filtered Debug build: zero warnings/errors. Direct executable: eight passed,
zero failed/skipped, including both Count-to-BackgroundColor directions and
same-peer reaffirmation. All three test source files retained their pre-change
SHA256 hashes, preserving the assertions and expected snapshots byte-for-byte.
Evidence: `TestResults/pci-participation-precheck.trx`,
`TestResults/pci-participation-precheck.log`, and
`TestResults/pci-participation-precheck-assertions.txt`.
Native Android/iOS handlers and application RTS remain unverified.

## November 29 composed implementer and platform snippet

`OPTMappableView` now retains one lazily created `MauiPropertyChangedInterop`.
The implementer owns reciprocal attachment, the single native/portable input
subscriptions, origin claims, per-property authority, participation pre-checks,
and publication flags. The control implements `IMauiPropertyChangedInterop`
(which includes the platform-context contract) and supplies two callbacks:
its protected native raiser and its virtual `(sender, e)` projection method.
Its explicit PublishPropertyChanged implementation only invokes its PCI event
with the prepared sender/arguments. Component-specific overrides still project
values and call base; the projection override point and native inheritance remain.

The CallerMemberName entry still creates raw BCL arguments. NativePublished and
PciPublished remain independent facts; the dictionary and winning Authority still
govern the routes. Same-peer reaffirmation installs no additional subscription.
All three test-source SHA256 hashes are unchanged. No portable production source,
assertion, snapshot, dependency version, or package source was changed.

The direct executable passed eight cases, zero failures/skips, including both
Count-handler-to-BackgroundColor directions and same-peer reaffirmation.
Evidence: `TestResults/pci-composed-interop.trx`, its `.log`, and
`TestResults/pci-composed-interop-assertions.txt`.

`../../Snippets/opplatform.snippet` contains the complete Visual Studio snippet.
Expand `opplatform`, set `name` and the native `base` (ContentView by default;
Button is selectable), and provide the corresponding concrete `NameImpl` with
an IOnePagePlatformContext constructor. The alternate constructor accepts an
existing IOnePagePortableContext for portable-first construction. Keep one helper
per control; no authority or subscription code belongs in each generated lateral.
Specialized value projection belongs in the retained virtual overload.

The exact expansion compiled as ContentView with a compile-only portable peer in
an external artifact directory; no Button fixture was added. The preview used the
same 50 installed packages as this bench, restored with the empty-source config.
The serial preview build succeeded with one transitive MSTEST0001 warning on
the compile-only assembly. The focused PCI build and suite succeeded; no warning
policy or assertions were weakened.
Native Android/iOS handlers and application RTS remain unverified.

### Author's PCI factory getter

The author replaced the separate CreateInterop method with the `PCI` factory
getter and nullable `_pci` backing field. Its first access constructs the helper
inline with the native raiser and virtual projection callbacks. The prototype
was tested as supplied; no source edit to that getter was required.
`opplatform.snippet` now uses the same getter and routes all calls through `PCI`.
The expanded snippet compiled successfully as ContentView, with the same single
transitive MSTest analyzer warning on the compile-only preview assembly.

Direct executable: eight passed, zero failed/skipped; both dependent-property
directions and same-peer reaffirmation remain green. The three assertion-source
hashes are unchanged. Evidence: `TestResults/pci-factory-getter.trx`, its `.log`,
and `TestResults/pci-factory-getter-assertions.txt`. The Button exercise remains
pending. The external ivsoftware-21.snippet catalog was not modified because its
sandbox write approval was declined; the updated standalone snippet is ready here.

## November 29 OPTMappableButton PCI coverage

`Nemesis_OnePageTestPCIButton` inherits the actual snippet-created
`OPTMappableButton`, retains the existing portable test contract/implementation,
and supplies independent MAUI BindableProperty Count storage plus numeric ARGB
adaptation of Button's native BackgroundColor. Its override applies portable values
and calls the inherited completion path; no fixture echo guard is added.

Four new cases exercise the Button while all eight existing cases remain unchanged:

- Both construction entry points retain one reciprocal owner/XOP; platform-first
  construction bypasses discovery, and portable-first discovery selects the Button.
- The two-way round trip retains the existing expected state/ordered event snapshots,
  native color/alpha assertions, five native events, five PCI events per endpoint,
  exact sender/argument identity, silent equal values, and application BindingContext.
  Reaffirming both laterals before the sequence must not duplicate subscriptions.
- Two dependent-property rows start Count from opposite endpoints. The platform PCI
  Count handler changes color through the other endpoint before Count returns.
  Every native/PCI Count and BackgroundColor event is counted. Each property must
  produce exactly one native notification and one PCI notification per endpoint,
  with synchronous color delivery, preserved origin and sender/argument identity,
  matching values and silent equal assignments.

The three added source files are discovered by the existing IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests project in
`verification/Nemesis.PCI.slnf`; no dependency, project wiring or implementation change was
needed. All five preexisting C# test/fixture files retain their pre-increment SHA256
hashes, including every assertion and expected snapshot.

Filtered Debug build passed with zero warnings/errors after correcting a new test's
peer reaffirmation to use the existing explicit portable-context setter. The first
build emitted the two existing portable resolver nullable warnings; warning policy
was unchanged. Direct executable: 12 passed, zero failed/skipped (five unchanged
baseline cases and seven Nemesis cases, four of them new Button cases).
Evidence: `TestResults/pci-button.trx`, `TestResults/pci-button.log`, and
`TestResults/pci-button-assertions.txt`.

This proves handler-free managed MAUI Button interop. Android/iOS native handlers,
UI binding/rendering and application deployment/startup were not exercised.

## November 29 test-owned platform fixtures and abstract portable base

The ContentView and Button platform laterals now live in `Fixtures/` within this
MSTest project. The ContentView source was recovered from this Prisma repository's
current HEAD, and the Button uses the same canonical snippet implementation already
exercised by the suite. Both retain the PCI factory getter and virtual projection
overload. The old link to the production placeholder was removed; SDK default
Compile inclusion picks up the local fixture files.

`Nemesis_TestMappableImpl` supplies the concrete portable test peer required now
that production OPMappableImpl is abstract. The test-project alias handles existing
direct construction and portable fixture inheritance without editing the eight
existing C# test/fixture files. Both constructors simply use the production base.
The production abstract implementation and snippet-pointer file retain their exact
pre-increment hashes. No production source or dependency was changed.

Filtered Debug build succeeded with two existing nullable warnings in the portable
resolver. The direct executable passed all twelve cases, zero failures/skips,
including both ContentView/Button property directions, same-peer reaffirmation,
bilateral construction, and both Count-handler-to-BackgroundColor directions for
each control. Native/PCI counts, origins, sender/argument identity, expected state
and ordered notification snapshots remain unchanged.

Evidence: `TestResults/pci-test-owned-fixtures.trx`, its `.log`, and
`TestResults/pci-test-owned-fixtures-assertions.txt`. This remains handler-free
managed MAUI verification; native Android/iOS UI and application RTS were not run.
