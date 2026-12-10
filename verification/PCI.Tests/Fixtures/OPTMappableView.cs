using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Maui.Mappable.Util;
using IVSoftware.OnePage.Portable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui;

/// <summary>
/// Exercises composed PCI while preserving ContentView inheritance and the projection override.
/// </summary>
/// <remarks>
/// Internal prototype only. The composed implementer owns attachment and notification arbitration.
/// </remarks>
internal class OPTMappableView : ContentView, IMauiPropertyChangedInterop
{
    /// <summary>
    /// Creates the portable peer around this existing platform endpoint.
    /// </summary>
    public OPTMappableView()
    {
        PCI.Attach(new OPMappableImpl(this));
    }

    /// <summary>
    /// Retains the supplied portable peer without creating another owner.
    /// </summary>
    public OPTMappableView(IOnePagePortableContext portable)
    {
        if (portable is not null)
        {
            PCI.Attach(portable);
        }
        else
        {
            this.ThrowHard<ArgumentNullException>("The portable argument must supply a portable peer.");
            PCI.Attach(new OPMappableImpl(this));
        }
    }

    /// <summary>
    /// Factory getter for PCI
    /// </summary>
    private MauiPropertyChangedInterop PCI
    {
        get
        {
            if (_pci is null)
            {
                _pci = new(this, propertyName => base.OnPropertyChanged(propertyName), OnPropertyChanged); 
            }
            return _pci;
        }
    }
    MauiPropertyChangedInterop? _pci = null;
        

    /// <summary>
    /// Exposes the portable owner retained by the composed implementer.
    /// </summary>
    public IOnePagePortableContext PortableContext => PCI.PortableContext;

    /// <summary>
    /// Delegates identity assignment to the portable owner.
    /// </summary>
    public Enum OnePageId { get => PortableContext.OnePageId; set => PortableContext.OnePageId = value; }

    /// <summary>
    /// Exposes the portable owner's canonical model node.
    /// </summary>
    public XElement XOP => PortableContext.XOP;

    /// <summary>
    /// Delegates model admission to the portable owner.
    /// </summary>
    public XElement PXOP { get => PortableContext.PXOP; set => PortableContext.PXOP = value; }

    /// <summary>
    /// Exposes the portable owner's lookup scope.
    /// </summary>
    public IOnePageDualKeyLookup? DKL => PortableContext.DKL;

    /// <summary>
    /// Identifies this control as the platform endpoint.
    /// </summary>
    public IOnePagePlatformContext PlatformContext => this;

    IOnePagePortableContext IOnePagePlatformContext.PortableContext
    {
        get => PortableContext;
        set => PCI.Attach(value);
    }

    /// <summary>
    /// Starts a raw local notification through the composed entry boundary.
    /// </summary>
    protected new virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PCI.OnPropertyChanged(propertyName);

    /// <summary>
    /// Provides the component-specific projection override before completing PCI publication.
    /// </summary>
    protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        PCI.OnPropertyChanged(sender, e);

    /// <summary>
    /// Publishes origin-preserving PCI notifications independently of the inherited native event.
    /// </summary>
    public new event PropertyChangedEventHandler? PropertyChanged;

    void IMauiPropertyChangedInterop.PublishPropertyChanged(PropertyChangeNotification notification) =>
        PropertyChanged?.Invoke(notification.Sender, notification.Args);
}
