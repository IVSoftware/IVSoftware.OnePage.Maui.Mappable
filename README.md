# IVSoftware.OnePage.Maui.Mappable

The native presentation side of a portable OnePage component. Keep the MAUI
control's native inheritance and the application's BindingContext while its
portable lateral owns shared behavior and model identity.

Enums describe component identity and relationships. XBoundObject binds the
retained runtime objects to the shared XElement model. The native lateral
presents that behavior rather than introducing another model or identity owner.

## What the package provides

- A canonical MAUI lateral scaffold with reciprocal portable-peer attachment,
  identity/model forwarding and native component lifetime notifications.
- Shared PCI helpers for native notifications, declared peer-property exchanges
  and reconciliation between CLR accessors and MAUI bindable-property values.
- The shared OnePage XAML namespace, component snippets and a packaged agent
  field guide. The portable library remains independent of MAUI.

## Canonical starting point

Use the package's `snippets/opmaui.snippet` together with `opportable` from
IVSoftware.OnePage.Portable.Mappable. For the same bare name `StatusView`, they
produce `IOnePageStatusView`, `OPStatusViewImpl` and `OPStatusView`.
The current source prepares this three-snippet set:

| Shortcut | Owning package | Purpose |
| --- | --- | --- |
| `opportable` | IVSoftware.OnePage.Portable.Mappable | Shared component contract and portable behavioral peer. |
| `opmaui` | IVSoftware.OnePage.Maui.Mappable | Native lateral paired with that portable peer. |
| `opxbvp` | IVSoftware.OnePage.Maui.Mappable | Two-way `BindableProperty` declaration for a component property. |

`opxbvp` supplies the bindable-property declaration; the component still supplies
its matching CLR property and portable behavior. The obsolete opplatform file
has been removed.

See the package [ReadMe](IVSoftware.OnePage.Maui.Mappable/ReadMe.md) for import and
usage, [AGENT.README.md](AGENT.README.md) for construction and PCI details, and
[release notes](RELEASE-NOTES.md) for the upcoming update and dated verification.

## Source scope

The library consumes published IVSoftware.OnePage.Portable.Mappable 1.0.0-beta.3
and IVSoftware.OnePage.Portable.Interface 1.0.0-beta.4 packages. Current helpers coordinate native/bindable
property notifications, declared peer exchanges and native component lifetime
reporting. Application navigation policy, domain models and component layout
remain with their established owners.

The library targets .NET 10 MAUI on Android, iOS, Mac Catalyst and Windows.
The demo and verification projects have their own dependency and execution scope.

## Release preparation

The next update stages `opxbvp` and refreshed onboarding. Its release version has
not been assigned; the project still declares 1.0.0-beta.0. Changed package
contents require a new version before publication.

The [December 13 verification](verification/MAUI-MAPPABLE-PREPUBLICATION-20261213.md)
records a clean Windows Debug build, 12/12 managed canonical-lateral checks and
a signed four-target Release package. That evidence predates the added `opxbvp`
package item and the current Interface dependency. Final package verification
for the upcoming update remains outstanding. Managed checks and cross-platform
compilation do not establish native Android/iOS handlers or application RTS.
