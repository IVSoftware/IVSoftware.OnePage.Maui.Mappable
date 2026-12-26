using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Microsoft.Maui.Platform;

namespace IVSoftware.OnePage.Maui.Mappable;

public static partial class Extensions
{
    /// <summary>
    /// Fits a button's single-line text to its actual content area by binary search.
    /// </summary>
    /// <remarks>
    /// Call on the UI thread after layout and after selecting the text and font.
    /// Measurements use a detached native label with matching typography; the button
    /// retains its control, input behavior, padding and requested dimensions.
    /// Returns false without changing FontSize when layout or native services are
    /// unavailable, text is empty, or the minimum font size does not fit.
    /// </remarks>
    public static bool TryAutoSizeFont(
        this Button button,
        double minimumFontSize = 4,
        double? maximumFontSize = null,
        double precision = 0.1)
    {
        ArgumentNullException.ThrowIfNull(button);
        if (!double.IsFinite(minimumFontSize) || minimumFontSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(minimumFontSize));
        if (!double.IsFinite(precision) || precision <= 0)
            throw new ArgumentOutOfRangeException(nameof(precision));
        if (maximumFontSize is { } maximum &&
            (!double.IsFinite(maximum) || maximum < minimumFontSize))
            throw new ArgumentOutOfRangeException(nameof(maximumFontSize));

        // A queued fit can outlive the window while the button still has a handler.
        if (button.Dispatcher.IsDispatchRequired ||
            button.Window?.Handler is null || !button.IsLoaded ||
            button.Handler?.MauiContext is not { } context)
            return false;

        var padding = button.Padding;
        var border = Math.Max(0, button.BorderWidth) * 2;
        var width = button.Width - padding.Left - padding.Right - border;
        var height = button.Height - padding.Top - padding.Bottom - border;
        if (string.IsNullOrWhiteSpace(button.Text) ||
            !double.IsFinite(width) || width <= 0 ||
            !double.IsFinite(height) || height <= 0)
            return false;

        var probe = new Label
        {
            Text = button.Text,
            FontFamily = button.FontFamily,
            FontAttributes = button.FontAttributes,
            FontAutoScalingEnabled = button.FontAutoScalingEnabled,
            CharacterSpacing = button.CharacterSpacing,
            TextTransform = button.TextTransform,
            LineBreakMode = LineBreakMode.NoWrap,
            Padding = 0,
        };
        var handler = probe.ToHandler(context);
        try
        {
            bool Fits(double fontSize)
            {
                probe.FontSize = fontSize;
                var measured = ((IView)probe).Measure(double.PositiveInfinity, double.PositiveInfinity);
                return double.IsFinite(measured.Width) && measured.Width > 0 &&
                    double.IsFinite(measured.Height) && measured.Height > 0 &&
                    measured.Width <= width && measured.Height <= height;
            }

            if (!Fits(minimumFontSize))
                return false;

            var low = minimumFontSize;
            var high = maximumFontSize ?? Math.Max(minimumFontSize, height * 2);
            if (Fits(high))
            {
                low = high;
            }
            else
            {
                // The fitting lower bound is retained; the upper bound never fits.
                for (var iteration = 0; iteration < 32 && high - low > precision; iteration++)
                {
                    var middle = low + (high - low) / 2;
                    if (Fits(middle)) low = middle;
                    else high = middle;
                }
            }

            if (!button.FontSize.Equals(low))
                button.FontSize = low;
            return true;
        }
        finally
        {
            probe.Handler = null;
            handler.DisconnectHandler();
        }
    }
}
