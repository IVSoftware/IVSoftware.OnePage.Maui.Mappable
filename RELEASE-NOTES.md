# Release notes

## Retire the unpublished composed prototype — December 13, 2026

- Remove MauiPropertyChangedInterop, IMauiPropertyChangedInterop, AuthorityINPC,
  AuthorityDictionary and PropertyChangeNotification from the library before
  its first NuGet publication. Only the superseded bench used that path.
- Preserve the retired sources and old expectations as text under
  verification/archive/composed-pci-20261213, with a hash manifest.
- Rename the maintained bench to IVSoftware.OnePage.Maui.Mappable.Nemesis.Tests
  and watermark its ownership in the project, source files and AGENTS.md.
- Verify the actual canonical portable/MAUI snippet expansions against published
  Portable.Mappable beta.3 and Interface beta.0: 12 managed cases pass.
- The existing canonical Extensions.cs and snippet boilerplate remain unchanged.
  These managed checks do not establish native Android/iOS runtime behavior.



## Canonical scaffold and documentation refresh — December 12, 2026

- Package opmaui as the canonical MAUI lateral template paired with opportable.
- Align imports with the current Interface package, expose the retained XBA and
  IOnePageDualKeyLookup contract, and make generated component types discoverable.
- Remove the stale unused InheritedNativeBindings declaration from the template.
- Preserve its existing peer attachment, PCI and native-component lifecycle flow.
- Replace outdated onboarding with the portable-forward, declarative-enum and
  live XBoundObject model explanation, plus a packaged AGENT.README.md guide.
- Remove the superseded opplatform snippet; only opportable and opmaui remain.

The MAUI package version remains 1.0.0-beta.0 in this ticket. Portable Mappable
beta.3 is prepared separately. No package publication is performed by this refresh.
