using IVSoftware.OnePage.Portable.Mappable;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Maui.Mappable
{
    public static class MauiAppBuilderExtensions
    {
        /// <summary>
        /// Optional call, but prevents XAML-only declarations from 
        /// being optimized out causing runtime assembly binding failures.
        /// </summary>
        public static MauiAppBuilder UseOnePage(this MauiAppBuilder builder)
        {
            // Ensure assemblies are loaded (and not optimized out) by referencing a known type.
            _ = typeof(IOnePageMappable);

            builder
            .ConfigureFonts(fonts =>
            {
                // REMEMBER!
                // The font file still needs to be manually
                // dropped into the Resources\Fonts directory.
                fonts.AddFont("onepage-icons.ttf", "onepage-icons");
            });
            return builder;
        }
    }
}
