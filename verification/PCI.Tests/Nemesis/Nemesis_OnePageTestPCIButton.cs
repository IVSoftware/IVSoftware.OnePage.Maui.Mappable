using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using IVSoftware.OnePage.Maui;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using Microsoft.Maui.Graphics;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

/// <summary>
/// Exercises OPTMappableButton PCI with independent MAUI Count storage and native BackgroundColor.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only OPTMappableButton subclass alongside the unchanged ContentView baseline.
/// - Only the adapter converts numeric ARGB to MAUI Color; the portable contract remains independent.
/// - The inherited MAUI notification remains observable; the prototype owns projection echo suppression.
/// </remarks>
internal sealed class Nemesis_OnePageTestPCIButton : OPTMappableButton, IOnePageTestPCI
{
    /// <summary>
    /// Retains the specialized portable instance supplied by the existing resolver.
    /// </summary>
    public Nemesis_OnePageTestPCIButton(IOnePagePortableContext portable) : base(portable) { }

    /// <summary>
    /// Selects the internal native fixture through the maintained application preview seam.
    /// </summary>
    internal static OnePageTestPCIImpl CreatePortablePair()
    {
        Framework.PreviewType += localPreview;
        try
        {
            return new OnePageTestPCIImpl();
        }
        finally
        {
            Framework.PreviewType -= localPreview;
        }

        void localPreview(object? sender, PreviewTypeEventArgs e)
        {
            if (e.BestImpl == typeof(OnePageTestPCIImpl))
            {
                e.BestUI = typeof(Nemesis_OnePageTestPCIButton);
            }
        }
    }

    /// <summary>
    /// Stores count independently in the native MAUI property system.
    /// </summary>
    public static readonly BindableProperty CountProperty =
        BindableProperty.Create(nameof(Count), typeof(int), typeof(Nemesis_OnePageTestPCIButton), default(int));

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
    /// Projects portable values while the prototype owns native and PCI echo handling.
    /// </summary>
    protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
    {
        if (eUnk is PortablePropertyChangedEventArgs && PortableContext is IOnePageTestPCI portable)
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

        base.OnPropertyChanged(sender, eUnk);
    }
}
