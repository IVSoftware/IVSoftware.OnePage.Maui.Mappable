# IVSoftware.OnePage.Maui.Mappable

The native presentation side of a portable OnePage component. Keep the MAUI
control's native inheritance and the application's BindingContext while its
portable lateral owns shared behavior and model identity.

Enums describe component identity and relationships. XBoundObject binds the
retained runtime objects to the shared XElement model. The native lateral
presents that behavior rather than introducing another model or identity owner.

## Canonical starting point

Use the package's `snippets/opmaui.snippet` together with `opportable` from
IVSoftware.OnePage.Portable.Mappable. For the same bare name `StatusView`, they
produce `IOnePageStatusView`, `OPStatusViewImpl` and `OPStatusView`.
Only the two canonical snippet files remain; the obsolete opplatform file has been removed.

See the package [ReadMe](IVSoftware.OnePage.Maui.Mappable/ReadMe.md) for import and
usage, [AGENT.README.md](AGENT.README.md) for construction and PCI details, and
[release notes](RELEASE-NOTES.md) for the snippet/documentation refresh.

## Source scope

Keep this checkout beside Portable Mappable. Interface contracts come from the
published IVSoftware.OnePage.Portable.Interface package. The platform library
references those portable owners. Current helpers coordinate native/bindable
property notifications, declared peer exchanges and native component lifetime
reporting. Application navigation policy, domain models and component layout
remain with their established owners.

The demo and platform targets have their own build/runtime validation scope.
Compiling generated snippet code against the maintained shared MAUI helpers does
not establish Android/iOS handler behavior or a signed multi-target package release.
