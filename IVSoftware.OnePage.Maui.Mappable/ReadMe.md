# IVSoftware.OnePage.Maui.Mappable

Keep the native control you need, and give its behavior a portable home.
OnePage's portable peer owns component behavior and model identity; the MAUI
lateral presents it through a native control while your application keeps its
own BindingContext.

Declarative enums describe identities and relationships. XBoundObject binds live
enum and object instances to an inspectable XElement model, so components can
find collaborators through identity and contracts. A portable component can be
developed headless and later presented by its native peer.

## The canonical pair

This package includes `snippets/opmaui.snippet`.
**IVSoftware.OnePage.Portable.Mappable** includes the matching
`snippets/opportable.snippet`. These supersede the older generic `opplatform`
and earlier lateral boilerplate for new Mappable components.

Import the files with **Tools > Code Snippets Manager > Visual C# > Import**.
They are in the restored package folders, normally beneath
`%USERPROFILE%\.nuget\packages`. Type `opportable` or `opmaui` and press **Tab**
twice.

Use the same bare `name` in both expansions, without prefixes or suffixes:
`StatusView` produces the shared `IOnePageStatusView` contract, the portable
`OPStatusViewImpl` and the native `OPStatusView`. Choose the native `base`,
such as `ContentView` or `Button`, when expanding opmaui. Add the portable
component's namespace import when the two projects use different namespaces.

The shared contract derives from IOnePageMappable, not from the portable context
role. The generated platform forwards XOP, XBA, identity and model admission to
its retained portable owner. It does not create a second owner for those values.

Either side can start the pair: `new OPStatusView()` creates its portable peer;
`new OPStatusViewImpl()` can discover the public native candidate when its
assembly is loaded. PreviewType gives the application a choice when discovery
cannot settle a role. The portable object remains valid when no native peer exists.

## Extend the component

Keep your component-specific properties and behavior in your partial classes.
The platform scaffold uses the existing MAUI property-change and two-way-binding
helpers under the portable peer's shared PCI authority. Keep native initialization,
reciprocal attachment and PlatformComponentCreated ordering intact.

Native handler availability does not imply completed layout or visibility.
The current template supplies the common scaffolding; it does not implement
application navigation, domain storage or component-specific layout.

See the packaged `AGENT.README.md` for a source-oriented field guide and
`RELEASE-NOTES.md` for the snippet/documentation refresh.

## OnePage XAML namespace

The OnePage packages use this shared namespace URI:

```xml
xmlns:op="http://schemas.ivsoftware.com/2026/onepage/maui/"
```

Each contributing package registers its own namespaces. Your new app-owned
component still uses its own CLR/XAML namespace unless you register that assembly.
The portable foundation retains no MAUI dependency.
