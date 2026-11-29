using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui
{
    /// <summary>
    /// Presents one portable mappable owner without occupying the application's BindingContext.
    /// </summary>
    public class OPMappable
        : ContentView
        , IOnePageMappable
        , IOnePagePlatformContext
    {
        /// <summary>
        /// Creates the portable peer around this existing platform endpoint.
        /// </summary>
        public OPMappable()
        {
            base.PropertyChanged += OnPropertyChanged;
            ((IOnePagePlatformContext)this).PortableContext = new OPMappableImpl(this);
        }

        /// <summary>
        /// Retains and attaches the supplied portable peer without creating another owner.
        /// </summary>
        public OPMappable(IOnePagePortableContext opimpl)
        {
            base.PropertyChanged += OnPropertyChanged;
            if (opimpl is not null)
            {
                ((IOnePagePlatformContext)this).PortableContext = opimpl;
            }
            else
            {
                // The ThrowHard pattern can be handled.
                this.ThrowHard<ArgumentNullException>($"The {nameof(opimpl)} argument must supply a portable peer.");
                // Fallback (we warned you).
                ((IOnePagePlatformContext)this).PortableContext = new OPMappableImpl(this);
            }
        }

        /// <summary>
        /// Retains the portable owner of identity and model admission.
        /// </summary>
        public IOnePageMappable PortableContext
        { 
            get;
            private set;
        } = null!;

        /// <summary>
        /// Delegates declared identity assignment to the portable owner.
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
        /// Exposes the lookup scope acquired by the portable owner.
        /// </summary>
        public DualKeyLookup? DKL => PortableContext.DKL;

        /// <summary>
        /// Identifies this control as the platform endpoint.
        /// </summary>
        public IOnePagePlatformContext PlatformContext => this;

        IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext.PortableContext;

        IOnePagePortableContext IOnePagePlatformContext.PortableContext
        {
            get => (IOnePagePortableContext)PortableContext;
            set
            {
                if (value is not null)
                {
                    if ((PortableContext is null || ReferenceEquals(PortableContext, value)) &&
                        (value.PlatformContext is null || ReferenceEquals(value.PlatformContext, this)))
                    {
                        bool changed = !ReferenceEquals(PortableContext, value);
                        PortableContext = value;
                        if (!ReferenceEquals(value.PlatformContext, this))
                        {
                            value.PlatformContext = this;
                        }
                        if (changed)
                        {
                            OnPropertyChanged(nameof(PortableContext));
                        }
                    }
                    else
                    {
                        this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                    }
                }
                else
                {
                    this.ThrowHard<ArgumentNullException>("The portable context must supply a portable peer.");
                }
            }
        }

        /// <summary>
        /// Raises raw BCL arguments for the platform pipeline to claim.
        /// </summary>
        protected new virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            OnPropertyChanged(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>
        /// Claims native changes, preserves portable changes, and stops returning platform markers.
        /// </summary>
        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
        {
            switch (eUnk)
            {
                case PlatformPropertyChangedEventArgs:
                    break;
                case PortablePropertyChangedEventArgs e:
                    PropertyChanged?.Invoke(sender, e);
                    break;
                default:
                    PropertyChanged?.Invoke(sender, new PlatformPropertyChangedEventArgs(this, eUnk));
                    break;
            }
        }

        /// <summary>
        /// Publishes native and portable notifications through the same origin-aware endpoint.
        /// </summary>
        /// <remarks>
        /// The inherited MAUI event remains native; its notifications enter the PCI pipeline once.
        /// </remarks>
        public new event PropertyChangedEventHandler? PropertyChanged;

        void IOnePagePlatformContext.OnPortablePropertyChanged(object? sender, PortablePropertyChangedEventArgs e) =>
            OnPropertyChanged(sender, e);
    }
}
