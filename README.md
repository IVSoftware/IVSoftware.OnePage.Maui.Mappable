> [!WARNING]
> ```text
>             VERSION 1.0.0 — BETA
>        MORE BETA VERSIONS ARE COMING
>
> ALL METHODS AND PROPERTIES IN THIS PACKAGE --
>        EVEN THOSE BASED ON REAL CODE --
>           ARE ENTIRELY FICTIONAL.
>
>    REFERENCES TO PUBLISHED NUGET BUNDLES
>        IN THE REAL IVS ECOSYSTEM ARE
>            IMPERSONATED...POORLY.
>
>       THE FOLLOWING CODEBASE CONTAINS
>  COARSE WORKING ASSUMPTIONS AND DUE TO ITS BETA
>       NATURE IT SHOULD NOT BE ADOPTED
>                  BY ANYONE.
> ```

**On a serious note:** We strive to avoid breaking changes in all but the most dire circumstances. However, we reserve the right to introduce breaking changes in any prerelease prior to the stable release of 1.0.0.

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

See the package [README](IVSoftware.OnePage.Maui.Mappable/README.md) for import and
usage, [AGENT.README.md](AGENT.README.md) for construction and PCI details, and
[release notes](RELEASE-NOTES.md) for beta.1.

## Source scope

Release uses Portable.Mappable 1.0.0-rc.0 and Interface 1.0.0-rc.1.
Keep optional workspace imports guarded with `Exists`. The managed verification
project exercises the generated ContentView and Button pairs against those
packages. The [December 13 report](verification/MAUI-MAPPABLE-PREPUBLICATION-20261213.md)
records the earlier baseline.
