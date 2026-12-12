# Native entry property exchange

December 12, 2026: all 14 focused direct-runner checks passed on ASTRALIS after the
specifically approved declared-alias repair and returning-alias guard. The earlier
13-case run exposed the duplicate returning notification; its assertion was kept.

This focused direct-runner project links the production MAUI exchange adapter,
actual portable source projects, and the current binding-slot, same-name status,
and declared-alias tests. It uses the same installed package identities as the
existing BindingSlot.Tests project.

Coverage includes Text/SearchText and Placeholder/PlaceholderText in both
directions; single publication; native and portable authority; unchanged
forwarded sender/argument identity; business two-way binding; native-binding and
peer validation; independent peer authority; and unrelated native notifications.

The older MappableSynchronizationTests integration source still references the
retired NSB SearchEntry.Text/source-owned-state API. It remains unchanged and is
not part of this focused project. No compatibility stub or production dependency
substitution is introduced. The linked TypeExchangeTests needed removal of one
unused import of an unreferenced MAUI Views namespace.

From the repository root, after restoring the declared packages:

```powershell
dotnet build verification/EntryExchange.Tests/EntryExchange.Tests.csproj --no-restore -c Debug /p:SignAssembly=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors= /p:GeneratePackageOnBuild=false
./verification/EntryExchange.Tests/bin/Debug/net10.0/EntryExchange.Tests.exe --report-trx
```

Actual WinUI TextBox input, the custom X's PerformClickableEvent route, and WinUI
automation Invoke are separate in-project demo witnesses. These managed checks
do not establish physical pointer or keyboard input coverage.
