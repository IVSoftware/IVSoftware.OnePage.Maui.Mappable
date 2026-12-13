using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Maui.Mappable.Util;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Maui.Mappable;

/// <summary>
/// Supplies the control-owned publication seam for composed MAUI property-change interop.
/// </summary>
public interface IMauiPropertyChangedInterop : IOnePagePlatformContext
{
    /// <summary>
    /// Raises the control's PCI event with the prepared sender and arguments.
    /// </summary>
    /// <remarks>
    /// Implement explicitly. The composed implementer owns origin claiming and publication flags.
    /// </remarks>
    [Careful("Explicit call only")]
    void PublishPropertyChanged(PropertyChangeNotification notification);
}
