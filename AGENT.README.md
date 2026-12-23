# Gabriel's MAUI lateral field guide

Updated December 12, 2026. This agent guide is also included in the NuGet.
It supplements developer instructions and the sibling portable Mappable guide;
it does not authorize implementation, Git or publication changes.
Source paths below are relative to this repository.

## What I scaffold

Start with the packaged `IVSoftware.OnePage.Maui.Mappable/snippets/opmaui.snippet`.
Expand the sibling Portable Mappable's opportable template with the same bare
component name. The result is IOnePageName, OPNameImpl and OPName. These are the
paired component templates. MAUI Mappable also ships `snippets/opxbvp.snippet`
for a two-way bindable-property declaration. Portable.Mappable also provides
four general helpers in `snippets/one-page.snippet`. The superseded opplatform file has been removed.

Use a native base that fits the component. Do not replace it with a template,
another control or a different layout just to obtain OnePage behavior.
The shared component contract derives from IOnePageMappable. The platform owns
IOnePagePlatformContext; the portable base owns IOnePagePortableContext.
Keep those roles distinct. The native class forwards Ready, XOP, DKL, OnePageId,
DerivedOnePageInterface and PXOP to the retained portable owner.

The paired implementation types are public so Common's loaded exported-type
inventory can discover them. A project reference is not an assembly-load event.
If the app supplies preview choices, install the handler before construction.

## Construction order I must preserve

1. A platform-first constructor creates the matching Impl with this endpoint.
2. A portable-first constructor retains the supplied matching Impl. It must not
   allocate another portable object.
3. Attachment rejects a different already-retained peer or an Impl already paired
   elsewhere. Reaffirming the same object is benign.
4. Subscribe to the retained portable stream, complete reciprocal attachment, run
   native initialization, mark initialization complete, then publish context change.
5. NotifyPlatformComponentCreated reports an initialized Handler.PlatformView.
   Track native reference identity so reconnecting can report a new lifetime
   without repeating the notification for the same native object.

The current scaffold has a FrameworkEventRaised hook for component-specific
preview fallback. It is installed before construction needs it. It is not a
second resolver. Respect a supplied BestPlatformContext and Handled state.
The stock hook makes no additional selection. Global subscriptions imply
retained lifetimes; a transient component needs an explicitly designed cleanup
policy, not an improvised snippet rewrite.

Do not turn handler creation into proof of layout completion or visibility.
Native-specific work stays on its UI thread and behind the existing abstraction.

## PCI is an authority path, not a BindingContext swap

The native OnPropertyChanged override calls HandleMauiNativePropertyChange.
Before attachment, native publication still occurs and pending notifications
are retained for replay. Once attached, the helper qualifies Native versus
Bindable provenance against the existing portable authority provider.

The (sender, args) projection path calls UpdateTwoWayBinding and enters the
Platform authority scope before native publication. The portable peer's
SynchronizePlatformProperty owns validated declared peer exchanges; the MAUI
adapter supplies native binding checks. Keep sender/argument identity and returning
alias guards intact. Component-specific conversion or projection belongs to the
component, not a duplicate generic synchronizer.

The template's hidden SetValue overloads enter Bindable authority for direct
calls through the generated type. Do not claim that hiding a method intercepts
every call made through MAUI's base APIs; retain the existing native stream helper.

The app keeps its BindingContext. The portable framework peer is a different
collaborator and remains usable without a UI. Use shared MAUI APIs so Android
work does not silently break the iOS path.

## Source anchors and limits

- `IVSoftware.OnePage.Maui.Mappable/snippets/opmaui.snippet`: canonical expansion.
- `IVSoftware.OnePage.Maui.Mappable/Extensions.cs`: native stream qualification,
  CLR/bindable reconciliation and declared property exchange.
- The unpublished composed PCI prototype was retired before the first MAUI package.
  Its sources and old bench are preserved as text under
  verification/archive/composed-pci-20261213. Use the canonical snippet and
  Extensions.cs; do not restore the old helper.
- The sibling Portable Mappable's OPMappableImpl owns identity, peer retention,
  XBA/XOP and offline replay. Its instance PreviewTypeEventArgs supplies candidates.
- `verification/EntryExchange.Tests` records focused managed exchange coverage.
  Those checks do not establish physical native input or Android/iOS handlers.

Check Agent annotations before changing generated boilerplate or real components.
The maintainer authorized the current template's import/public-type/XBA/DKL and
removed-type compatibility corrections, while preserving its attachment, PCI and
native-lifecycle flow. That exception does not approve unrelated future edits.
Installed-package checks, direct runners and generated-script signing/warning
defaults follow the canonical developer First Principles.

## Clipboard assistance when authoring test limits

`IVSoftware.OnePage.Portable.Mappable.MSTest/TestClass_Genesis.cs`, method
`Test_GenesisBatteries`, demonstrates this skill. `ToClipboard()` copies raw
output; `ToClipboardAssert()` and `ToClipboardExpected()` prepare text that a
developer can paste into test source while writing or revising a test. The
reviewed expected values and assertions define the regression test independently
of those authoring helpers.

Preserve the method's `Debugger.IsAttached` guards, handwritten expected limits
and assertions. Ask the user for clipboard access before running these
verifications, explaining that helper calls can overwrite existing clipboard
contents. Resolve the permission rather than omitting handwritten verification
or removing helpers. Review generated limits before accepting a baseline;
regenerating expected values merely to pass a failure defeats the regression.

## Optional OnePage workspace imports

Agreed December 20, 2026. Whenever encountering a OnePage `.csproj`, guard
optional workspace imports such as `OnePage.Source.prop` with an `Exists(...)`
condition using the exact existing `Project` path. Check forwarding `.props`
files as well, and retain any existing condition by adding `And Exists(...)`.

Standalone repositories must evaluate without sibling umbrella files. Preserve
the current NuGet/source reference conditions, dependency versions, and explicit
source selections. Keep required SDK/package imports required; a present but
malformed optional file must still fail normally.

See the [canonical invariant](D:/Codex/IVSoftware/Quatch/Gabriel.Reference/FIRST-PRINCIPLES.md#invariant--optional-onepage-workspace-imports)
and [core field guide](D:/Codex/IVSoftware/Quatch/Gabriel.Reference/AGENT.README.md)
for the XML pattern and verification boundaries. This guidance does not authorize
Git changes, publication, or unrelated project changes.
