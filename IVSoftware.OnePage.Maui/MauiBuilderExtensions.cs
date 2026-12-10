using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Maui
{
    public static class MauiAppBuilderExtensions
    {
        /// <summary>
        /// Required call.
        /// </summary>
        public static MauiAppBuilder UseOnePage(this MauiAppBuilder builder)
        {
            // Ensure this assembly is preserved by referencing a known type.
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
