# IVSoftware.OnePage.Maui.Mappable

Keep the native control you need, and give it a portable peer. The composed
`MauiPropertyChangedInterop` handles Property Changed Interop (PCI), while your
control keeps its native inheritance and your app keeps its own `BindingContext`.

## Use the snippet

The package includes `snippets/opmaui.snippet`. Find it in the restored package
folder, normally beneath `%USERPROFILE%\.nuget\packages`.

In Visual Studio, open **Tools > Code Snippets Manager**, select **Visual C#**, and
import the file. Type `opmaui` in your C# file and press **Tab** twice. Set `name`
to match the portable class, such as `StatusView`, and choose a native `base`,
such as `ContentView` or `Button`. Add the using directives listed at the top of
the expansion to your file.
The [Visual Studio import guide](https://learn.microsoft.com/en-us/visualstudio/ide/walkthrough-creating-a-code-snippet?view=visualstudio)
shows the import steps.

Create `StatusViewImpl` in your portable project with the `opportable` snippet
from **IVSoftware.OnePage.Portable.Mappable**.

## Write it yourself

With that portable peer in place, this is a complete code-only MAUI control:

```csharp
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using IVSoftware.OnePage.Maui.Mappable;
using IVSoftware.OnePage.Maui.Mappable.Util;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Xml.Linq;
using Microsoft.Maui.Controls;

public class StatusView : ContentView, IMauiPropertyChangedInterop
{
    public StatusView() => PCI.Attach(new StatusViewImpl(this));

    public StatusView(IOnePagePortableContext portable) => PCI.Attach(portable);

    private MauiPropertyChangedInterop PCI
    {
        get
        {
            if (_pci is null)
            {
                _pci = new(this, name => base.OnPropertyChanged(name), OnPropertyChanged);
            }
            return _pci;
        }
    }
    private MauiPropertyChangedInterop? _pci;

    public IOnePagePortableContext PortableContext => PCI.PortableContext;
    public IOnePagePlatformContext PlatformContext => this;
    public Enum OnePageId { get => PortableContext.OnePageId; set => PortableContext.OnePageId = value; }
    public XElement XOP => PortableContext.XOP;
    public XElement PXOP { get => PortableContext.PXOP; set => PortableContext.PXOP = value; }
    public DualKeyLookup? DKL => PortableContext.DKL;

    IOnePagePortableContext IOnePagePlatformContext.PortableContext
    {
        get => PortableContext;
        set => PCI.Attach(value);
    }

    protected new virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PCI.OnPropertyChanged(propertyName);

    protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        PCI.OnPropertyChanged(sender, e);

    public new event PropertyChangedEventHandler? PropertyChanged;

    void IMauiPropertyChangedInterop.PublishPropertyChanged(PropertyChangeNotification notification) =>
        PropertyChanged?.Invoke(notification.Sender, notification.Args);
}
```

Start with `new StatusView()` or let `new StatusViewImpl()` discover the platform
peer. The pair shares one portable owner and one model node.

For component-specific values, override the `(sender, e)` method, apply the values,
and call `base.OnPropertyChanged(sender, e)`. PCI coordinates the notifications;
your component supplies the value projection.


## OnePage XAML namespace

Use the same declaration for OnePage Mappable and Clickables:

```xml
xmlns:op="http://schemas.ivsoftware.com/2026/onepage/maui/"
```

MAUI PCI helpers live in `IVSoftware.OnePage.Maui.Mappable`; the capability name
stays singular. This assembly registers its own namespaces and the referenced
Portable Mappable namespaces through `XmlnsDefinition`. Portable libraries remain
independent of MAUI. The URI, including its trailing slash, stays stable across
package versions. Each package contributes its own registrations without creating
a dependency on every other OnePage package.
