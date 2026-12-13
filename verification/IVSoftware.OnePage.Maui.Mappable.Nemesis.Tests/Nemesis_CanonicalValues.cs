// Nemesis-owned verification of the actual canonical lateral snippets.
using System.ComponentModel;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

/// <summary>
/// Declares independently stored values exchanged by the generated lateral pairs.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; portable values and metadata contain no native control dependency.
/// </remarks>
public interface INemesisPciValues : IOnePageTypeExchangeAbstraction
{
    [OnePageTypeExchangeAbstraction<INemesisPciValues>(nameof(Count), false)]
    int Count { get; set; }

    [OnePageTypeExchangeAbstraction<INemesisPciValues>(nameof(BackgroundColor), false)]
    nint BackgroundColor { get; set; }
}

/// <summary>
/// Adds app-owned value behavior to the canonical portable ContentView lateral.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; the production base owns attachment, authority and publication.
/// </remarks>
public partial class OPNemesisPciViewImpl
{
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
    private int _count;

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
    private nint _backgroundColor;
}

/// <summary>
/// Adds independent native storage to the canonical ContentView scaffold.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; only this component converts numeric ARGB to native Color.
/// </remarks>
public partial class OPNemesisPciView
{
    public static readonly BindableProperty CountProperty =
        BindableProperty.Create(nameof(Count), typeof(int), typeof(OPNemesisPciView), 0);

    public int Count
    {
        get => (int)GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    nint INemesisPciValues.BackgroundColor
    {
        get => base.BackgroundColor?.ToInt() ?? 0;
        set => base.BackgroundColor = Color.FromInt(unchecked((int)value));
    }
}

/// <summary>
/// Adds app-owned value behavior to the canonical portable Button lateral.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; behavior is independent of the native control type.
/// </remarks>
public partial class OPNemesisPciButtonImpl
{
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
    private int _count;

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
    private nint _backgroundColor;
}

/// <summary>
/// Adds independent native storage to the canonical Button scaffold.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; inherited MAUI color storage is observed directly.
/// </remarks>
public partial class OPNemesisPciButton
{
    public static readonly BindableProperty CountProperty =
        BindableProperty.Create(nameof(Count), typeof(int), typeof(OPNemesisPciButton), 0);

    public int Count
    {
        get => (int)GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    nint INemesisPciValues.BackgroundColor
    {
        get => base.BackgroundColor?.ToInt() ?? 0;
        set => base.BackgroundColor = Color.FromInt(unchecked((int)value));
    }
}
