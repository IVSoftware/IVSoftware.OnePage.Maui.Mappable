# Bindable-slot reconciliation checks

This isolated, handler-free MSTest executable links the production Maui.Mappable
`Extensions.cs` and references the sibling Portable.Mappable source project.
Keep the two repositories as siblings under `OnePage (Prisma)`.
The existing PCI bench is unchanged.

The fixture mirrors the current component wiring: portable-backed CLR accessors,
the shared portable authority dictionary, a shadowed SetValue, native notification
interception, and portable-to-native projection. Real MAUI Binding expressions
exercise the base BindableObject path independently of the shadowed setter.
A test-only dispatcher runs notifications synchronously and restores the previous
provider after each case. Native dispatch and cross-thread delivery are unverified.

Three cases cover a OneWay binding, explicit TwoWay on a OneWay-default property,
and an inherited-property write requiring no portable copy. Assertions check
portable and slot values, reverse binding direction, exact native notification
values/counts, equal-value silence, and retained application BindingContext.

Use installed canonical nuget.org packages with the existing offline configuration:

```powershell
dotnet restore ./verification/BindingSlot.Tests/BindingSlot.Tests.csproj --configfile ../IVSoftware.OnePage.Portable.Mappable/verification/NuGet.WinForms.Offline.Config /p:NuGetAudit=false
dotnet build ./verification/BindingSlot.Tests/BindingSlot.Tests.csproj --no-restore -c Debug /p:SignAssembly=false /p:GeneratePackageOnBuild=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
./verification/BindingSlot.Tests/bin/Debug/net10.0/BindingSlot.Tests.exe --report-trx --results-directory ./verification/BindingSlot.Tests/TestResults --timeout 45s
```

Verify installed package provenance/content before building. These managed checks
do not verify native Android/iOS handlers, rendering, deployment, or app startup.
Portable setter normalization/rejection is outside this two-change increment.
