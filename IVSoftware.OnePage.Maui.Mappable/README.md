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

# Give your portable OnePage component a MAUI control

**[Install the Visual Studio code snippets](#install-the-snippets)**

Picking up where the [Portable.Mappable README](https://www.nuget.org/packages/IVSoftware.OnePage.Portable.Mappable/1.0.0-rc.0#readme-body-tab)
left off, let's give `OPStatusViewImpl` a native `ContentView`. Keep your
page's `BindingContext`. The control has a separate `PortableContext` for
OnePage behavior, identity and property synchronization.

1. In your portable project, expand the **`opportable`** Visual Studio code
   snippet with `StatusView` to generate `IOnePageStatusView` and `OPStatusViewImpl`.
2. In your MAUI project, expand **`opmaui`** with the same name and choose
   `ContentView` as the base. Import the portable namespace if needed.
3. Create the generated control and await the portable peer's readiness.

```csharp
var view = new OPStatusView();
await view.Ready;
OPStatusViewImpl status = view.PortableContext;
```

The control forwards `Ready` and `XOP` to the same portable instance.
Choose `Button` as the base instead when you want native button behavior.

## Install the snippets

After restoring the packages, run `tools/Install-IVSSnippets.ps1` from
`IVSoftware.OnePage.Portable.Interface` 1.0.0-rc.1 to discover the snippets.
Or use **Tools > Code Snippets Manager > Visual C# > Import** in Visual Studio.
Under `%USERPROFILE%\.nuget\packages`, open each restored version's `snippets` folder.

| Package | Import |
| --- | --- |
| IVSoftware.OnePage.Portable.Mappable 1.0.0-rc.0 | `opportable.snippet` |
| IVSoftware.OnePage.Maui.Mappable 1.0.0-beta.1 | `opmaui.snippet` and `opxbvp.snippet` |

Type a shortcut in the C# editor and press **Tab** twice.

## Give the control a bindable caption

In a separate `OPStatusView` partial, expand **`opxbvp`** with `Caption`,
`string` and `OPStatusView`. It generates `CaptionProperty` with a two-way
default binding mode and a null default value. Add the CLR wrapper yourself.

```csharp
public string? Caption
{
    get => (string?)GetValue(CaptionProperty);
    set => SetValue(CaptionProperty, value);
}
```

Now a page can bind `Caption="{Binding Status}"`. If the portable component
also needs this value, declare its peer exchange in your component code.
The two-way MAUI binding and the portable exchange are separate decisions.

## Choosing the starting side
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
It uses Portable.Mappable 1.0.0-rc.0 and Interface 1.0.0-rc.1.
The 12 managed ContentView and Button checks exercise peer attachment and
property synchronization without native handlers. Rendering and layout
still need verification in your app.
