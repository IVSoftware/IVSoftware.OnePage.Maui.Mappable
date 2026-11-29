using IVSoftware.OnePage.Maui.Mappable.Enums;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui
{
    /// <summary>
    /// Presents one portable mappable owner without occupying the application's BindingContext.
    /// </summary>
    /// <remarks>
    /// Internal prototype only
    /// </remarks>
    internal class OPTMappableView
        : ContentView
        , IOnePageMappable
        , IOnePagePlatformContext
    {
        /// <summary>
        /// Creates the portable peer around this existing platform endpoint.
        /// </summary>
        public OPTMappableView()
        {
            // Subscribe to native INPC. Forward to (sender e) version.
            base.PropertyChanged += OnBaseClassPropertyChanged;

            // We know this type at compile time.
            ((IOnePagePlatformContext)this).PortableContext = new OPMappableImpl(this);
        }

        /// <summary>
        /// Retains and attaches the supplied portable peer without creating another owner.
        /// </summary>
        public OPTMappableView(IOnePagePortableContext opimpl)
        {
            // Subscribe to native INPC. Forward to (sender e) version.
            base.PropertyChanged += OnBaseClassPropertyChanged;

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
        public IOnePagePortableContext PortableContext
        {
            get => _portableContext;
            private set
            {
                if(value is IOnePagePortableContext valid)
                {
                    _portableContext = valid;
                }
                else
                {
                    // Throw pattern is non-terminal if handled.
                    this.ThrowHard<InvalidCastException>($"PortableContext must be {nameof(IOnePagePortableContext)}");
                    // We warned you
                    _portableContext = new OPMappableImpl();
                }
                _portableContext.PropertyChanged += (sender, eUnk) =>
                {
                    switch (eUnk)
                    {
                        case PortablePropertyChangedEventArgs e:
                            OnPropertyChanged(sender, e);
                            break;
                        case PlatformPropertyChangedEventArgs:
                            // Circularity stops here
                            break;
                        default:
                            OnPropertyChanged(sender, new PortablePropertyChangedEventArgs(this, eUnk));
                            break;
                    }
                };
            }
        }
        private IOnePagePortableContext _portableContext = null!;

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

        /// <summary>
        /// Exposes explicit public setter.
        /// </summary>
        IOnePagePortableContext IOnePagePlatformContext.PortableContext
        {
            get => PortableContext;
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

        private void OnBaseClassPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var authority = Authority[e.PropertyName ?? string.Empty];

            using (authority.RequestAuthority(AuthorityINPC.Native))
            {
                switch (authority.Authority)
                {
                    case AuthorityINPC.Native:
                        OnPropertyChanged(sender, e);
                        break;
                    case AuthorityINPC.New:
                        break;
                    default:
                        this.ThrowHard<NotSupportedException>(
                            $"The {authority.Authority.ToFullKey()} case is not supported.");
                        break;
                }
            }
        }

        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
        {
            switch (eUnk)
            {
                case PlatformPropertyChangedEventArgs:
                    // This notification has completed its round trip.
                    break;
                default:
                    var authority = Authority[eUnk.PropertyName ?? string.Empty];

                    using (authority.RequestAuthority(AuthorityINPC.New))
                    {
                        switch (eUnk)
                        {
                            case PortablePropertyChangedEventArgs e:
                                // Native value projection supplies its own MAUI notification.
                                PropertyChanged?.Invoke(sender, e);
                                break;
                            default:
                                switch (authority.Authority)
                                {
                                    case AuthorityINPC.Native:
                                        // The native event has already been raised.
                                        break;
                                    case AuthorityINPC.New:
                                        base.OnPropertyChanged(eUnk.PropertyName);
                                        break;
                                    default:
                                        this.ThrowHard<NotSupportedException>(
                                            $"The {authority.Authority.ToFullKey()} case is not supported.");
                                        break;
                                }

                                PropertyChanged?.Invoke(
                                    sender, new PlatformPropertyChangedEventArgs(this, eUnk));
                                break;
                        }
                    }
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

        class AuthorityDictionary : Dictionary<string, AuthorityEpochProvider<AuthorityINPC>>
        {
            public new AuthorityEpochProvider<AuthorityINPC> this[string key]
            {
                get
                {
                    if (!TryGetValue(key, out var authority))
                    {
                        authority = new AuthorityEpochProvider<AuthorityINPC>();
                        base[key] = authority;
                    }
                    return authority;
                }
                set
                {
                    base[key] = value;
                }
            }
        }

        AuthorityDictionary Authority { get; } = new();
    }
}
