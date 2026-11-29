using System.ComponentModel;
using IVSoftware.OnePage.Maui;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using Microsoft.Maui.Graphics;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

/// <summary>
/// Exercises PCI with an independent MAUI count property and the inherited native color property.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only OPMappable subclass alongside the existing baseline.
/// - Only the adapter converts numeric ARGB to MAUI Color; the portable contract remains independent.
/// - The inherited MAUI notification remains observable while mapped projection echoes stop here.
/// </remarks>
public sealed class OnePageTestPCI : OPMappable, IOnePageTestPCI
{
    /// <summary>
    /// Retains the specialized portable instance supplied by the existing resolver.
    /// </summary>
    public OnePageTestPCI(IOnePagePortableContext portable) : base(portable) { }

    /// <summary>
    /// Stores count independently in the native MAUI property system.
    /// </summary>
    public static readonly BindableProperty CountProperty =
        BindableProperty.Create(nameof(Count), typeof(int), typeof(OnePageTestPCI), default(int));

    /// <summary>
    /// Exposes the native count without delegating its storage to the portable peer.
    /// </summary>
    public int Count
    {
        get => (int)GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    nint IOnePageTestPCI.BackgroundColor
    {
        get => base.BackgroundColor?.ToInt() ?? 0;
        set => base.BackgroundColor = Color.FromInt(unchecked((int)value));
    }

    /// <summary>
    /// Projects portable values and suppresses only the native echo of the projected property.
    /// </summary>
    protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
    {
        if (eUnk is PortablePropertyChangedEventArgs && PortableContext is IOnePageTestPCI portable)
        {
            string? previousProjection = _projectingProperty;
            _projectingProperty = eUnk.PropertyName;
            try
            {
                switch (eUnk.PropertyName)
                {
                    case nameof(Count):
                        Count = portable.Count;
                        break;
                    case nameof(BackgroundColor):
                        ((IOnePageTestPCI)this).BackgroundColor = portable.BackgroundColor;
                        break;
                }
            }
            finally
            {
                _projectingProperty = previousProjection;
            }

            base.OnPropertyChanged(sender, eUnk);
        }
        else if (_projectingProperty is null || eUnk.PropertyName != _projectingProperty)
        {
            base.OnPropertyChanged(sender, eUnk);
        }
    }
    private string? _projectingProperty;
}
