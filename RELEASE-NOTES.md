# Release notes

## Next release

- Refresh opmaui from the maintainer's authored bundle, including companion
  guidance, contract-based XBA forwarding, and portable event sender checks.
- Refresh opxbvp from the same authored source; declaration behavior is unchanged.
- Preserve the current Interface namespace imports in packaged snippets.

Snippet source refresh only; publication and package-version selection remain
separate. Static packaging and expansion checks do not establish compilation.

## Unreleased — December 14, 2026

This section describes the next update in source. The project still declares
1.0.0-beta.0; assign a new immutable package version before publication.

### Component onboarding and snippets

- Include `snippets/opxbvp.snippet` in the MAUI package, preserving the existing
  bindable-property template from the retained OnePage snippet bundle.
- Document the three-snippet set: opportable in Portable Mappable, and opmaui
  plus opxbvp in MAUI Mappable. Clarify that opxbvp declares the two-way bindable
  slot; component-owned CLR properties and behavior remain separate.
- Describe the maintained native notification/property-exchange helpers, retained
  peer ownership, independent application BindingContext and XAML namespace.
- The current library references published Portable.Mappable 1.0.0-beta.3 and
  Interface 1.0.0-beta.4; source checkouts do not replace those package boundaries.

### Verification status

The added snippet's XML and package-item declarations were checked under FAF.
The documentation refresh is source review only; no package build or publication
is performed by either increment.

December 13 verification passed 12/12 managed canonical-lateral cases and produced
a signed Release package for all four library targets. Those results belong to
that recorded snapshot, before opxbvp packaging and the current Interface
dependency. Verify the final package's dependencies, snippets and documentation
after selecting its new version. Native Android/iOS runtime behavior remains
unverified by these managed checks. See the repository's
`verification/MAUI-MAPPABLE-PREPUBLICATION-20261213.md` for historical evidence.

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
