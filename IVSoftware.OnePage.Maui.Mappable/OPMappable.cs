using IVSoftware.OnePage.Portable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui
{
    public class OPMappable
        : ContentView
        , IOnePageMappable
    {
        public OPMappable() => PortableContext = new OPMappableImpl();
        public OPMappable(IOnePagePortableContext opimpl)
        {
            if (opimpl is IOnePageMappable opm)
            {
                PortableContext = (IOnePageMappable)opimpl;
            }
            else
            {
                // The ThrowHard pattern can be handled.
                this.ThrowHard<ArgumentException>($"The {nameof(opimpl)} argument must be assignable to {nameof(IOnePageMappable)}");
                // Fallback (we warned you).
                PortableContext = new OPMappableImpl();
            }
        }
        public IOnePageMappable PortableContext
        { 
            get;
            private set;
        }
        public Enum OnePageId { get => PortableContext.OnePageId; set => PortableContext.OnePageId = value; }

        public XElement XOP => PortableContext.XOP;

        public XElement PXOP { get => PortableContext.PXOP; set => PortableContext.PXOP = value; }

        public DualKeyLookup? DKL => PortableContext.DKL;

        public IOnePagePlatformContext? PlatformContext => PortableContext.PlatformContext;

        IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext.PortableContext;
    }
}
