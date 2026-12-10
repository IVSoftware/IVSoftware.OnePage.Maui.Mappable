using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

/// <summary>
/// Provides a portable test vocabulary for numeric color and count changes.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only contract alongside the existing PCI baseline.
/// - BackgroundColor carries signed 32-bit ARGB in nint; no native color object crosses this contract.
/// </remarks>
public interface IOnePageTestPCI : IOnePageMappable
{
    /// <summary>
    /// Exchanges the fixture's platform-independent ARGB value.
    /// </summary>
    nint BackgroundColor { get; set; }

    /// <summary>
    /// Exchanges count state through the same PCI route.
    /// </summary>
    int Count { get; set; }
}

/// <summary>
/// Owns portable count and numeric color state for Nemesis PCI verification.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only portable peer with no MAUI API usage.
/// - Local assignments use the bvp shape; platform-origin updates retain their original notification.
/// </remarks>
public sealed class OnePageTestPCIImpl : OPMappableImpl, IOnePageTestPCI
{
    /// <summary>
    /// Lets the maintained resolver construct the platform fixture around this owner.
    /// </summary>
    public OnePageTestPCIImpl() { }

    /// <summary>
    /// Retains the count and notifies only when its value changes.
    /// </summary>
    public int Count
    {
        get => _count;
        set
        {
            if (!Equals(_count, value))
            {
                _count = value;
                OnPropertyChanged();
            }
        }
    }
    int _count = default;

    /// <summary>
    /// Retains the portable color code and notifies only when its value changes.
    /// </summary>
    public nint BackgroundColor
    {
        get => _backgroundColor;
        set
        {
            if (!Equals(_backgroundColor, value))
            {
                _backgroundColor = value;
                OnPropertyChanged();
            }
        }
    }
    nint _backgroundColor = default;

    /// <summary>
    /// Adopts native values before forwarding their existing platform-origin notification.
    /// </summary>
    protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
    {
        if (eUnk is PlatformPropertyChangedEventArgs && PlatformContext is IOnePageTestPCI platform)
        {
            switch (eUnk.PropertyName)
            {
                case nameof(Count):
                    _count = platform.Count;
                    break;
                case nameof(BackgroundColor):
                    _backgroundColor = platform.BackgroundColor;
                    break;
            }
        }

        base.OnPropertyChanged(sender, eUnk);
    }
}
