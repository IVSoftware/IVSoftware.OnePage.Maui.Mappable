# IVSoftware.OnePage.Maui.Mappable

Keep the native control you need, and give its behavior a portable home.
OnePage's portable peer owns component behavior and model identity; the MAUI
lateral presents it through a native control while your application keeps its
own BindingContext.

Declarative enums describe identities and relationships. XBoundObject binds live
enum and object instances to an inspectable XElement model, so components can
find collaborators through identity and contracts. A portable component can be
developed headless and later presented by its native peer.

## Canonical snippets

This package includes `snippets/opmaui.snippet` and `snippets/opxbvp.snippet`.
**IVSoftware.OnePage.Portable.Mappable** includes the matching
`snippets/opportable.snippet`. These supersede the older generic `opplatform`
and earlier lateral boilerplate for new Mappable components.

Import the files with **Tools > Code Snippets Manager > Visual C# > Import**.
They are in the restored package folders, normally beneath
`%USERPROFILE%\.nuget\packages`. Type `opportable` or `opmaui` and press **Tab**
twice. Use `opxbvp` to add the existing two-way `BindableProperty` declaration;
its placeholders select the property type, name, and declaring class. These
three shortcuts are the starting points for MAUI component authoring.

`opxbvp` generates the static bindable-property declaration. Supply the matching
CLR property and its portable behavior in your component partials; the snippet
does not create either accessor or a synchronization policy. It declares a
`null` default value, so review that default for the chosen property type.

Use the same bare `name` in both expansions, without prefixes or suffixes:
`StatusView` produces the shared `IOnePageStatusView` contract, the portable
`OPStatusViewImpl` and the native `OPStatusView`. Choose the native `base`,
such as `ContentView` or `Button`, when expanding opmaui. Add the portable
component's namespace import when the two projects use different namespaces.

The shared contract derives from IOnePageMappable, not from the portable context
role. The generated platform forwards XOP, Ready, identity and model admission to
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

`HandleMauiNativePropertyChange` qualifies native notifications and reports
pre-attachment notifications for the scaffold's offline replay.
`UpdateTwoWayBinding` applies declared peer exchanges through the portable owner
or reconciles a writable CLR property with its matching `BindableProperty` slot.
The helper works under the caller's current authority. The hidden `SetValue`
overloads in the scaffold cooperate with that path; native notifications also
cover calls through MAUI base types.

Native handler availability does not imply completed layout or visibility.
The current template supplies the common scaffolding; it does not implement
application navigation, domain storage or component-specific layout.

See the packaged `AGENT.README.md` for a source-oriented field guide and
`RELEASE-NOTES.md` for the update's scope and verification status.

## OnePage XAML namespace

The OnePage packages use this shared namespace URI:

```xml
xmlns:op="http://schemas.ivsoftware.com/2026/onepage/maui/"
```

Each contributing package registers its own namespaces. Your new app-owned
component still uses its own CLR/XAML namespace unless you register that assembly.
The portable foundation retains no MAUI dependency.

## Platform and verification scope

This library targets .NET 10 MAUI on Android, iOS, Mac Catalyst and Windows.
Its current source consumes Portable.Mappable 1.0.0-beta.3 and Interface
1.0.0-beta.6 through published package references.

The December 13 canonical-lateral bench passed all 12 handler-free managed cases
for ContentView and Button construction, peer retention, property round trips,
dependent updates and rejected foreign attachments. A signed four-target Release
package was also built at that checkpoint. Those results predate the added
opxbvp package item and the current Interface dependency. Final package validation
for the upcoming update remains pending; these checks do not establish native
Android/iOS handler behavior, rendering or application startup.
