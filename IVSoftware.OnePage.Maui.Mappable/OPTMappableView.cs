using IVSoftware.OnePage.Maui.Mappable.Enums;
using IVSoftware.OnePage.Maui.Mappable.Util;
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
                if (value is IOnePagePortableContext valid)
                {
                    localRetain(valid);
                }
                else
                {
                    // Throw pattern is non-terminal if handled.
                    this.ThrowHard<InvalidCastException>($"PortableContext must be {nameof(IOnePagePortableContext)}");
                    // We warned you
                    localRetain(new OPMappableImpl());
                }

                void localRetain(IOnePagePortableContext context)
                {
                    if (!ReferenceEquals(_portableContext, context))
                    {
                        if (_portableContext is not null)
                        {
                            _portableContext.PropertyChanged -= OnPortableContextPropertyChanged;
                        }

                        _portableContext = context;
                        _portableContext.PropertyChanged += OnPortableContextPropertyChanged;
                    }
                }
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
            DispatchPropertyChanged(sender, e, AuthorityINPC.Native);
        }

        private void OnPortableContextPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e)
            {
                case PlatformPropertyChangedEventArgs:
                    // The portable peer is returning a platform-origin notification.
                    break;
                default:
                    DispatchPropertyChanged(sender, e, AuthorityINPC.New);
                    break;
            }
        }

        /// <summary>
        /// Starts a local change with raw BCL arguments before virtual projection begins.
        /// </summary>
        protected new virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            DispatchPropertyChanged(this, new PropertyChangedEventArgs(propertyName), AuthorityINPC.New);

        /// <summary>
        /// Holds the property's first authority through projection and both notification surfaces.
        /// </summary>
        private void DispatchPropertyChanged(object? sender, PropertyChangedEventArgs e, AuthorityINPC origin)
        {
            var authority = Authority[e.PropertyName ?? string.Empty];
            bool initializeContext = authority.IsZero();

            using (authority.RequestAuthority(origin))
            {
                var notification = GetNotification(authority, initializeContext, sender, e);
                if (origin == AuthorityINPC.Native)
                {
                    notification.NativePublished = true;
                }

                switch (authority.Authority)
                {
                    case AuthorityINPC.Native:
                        if (origin == AuthorityINPC.Native)
                        {
                            localProject();
                        }
                        break;
                    case AuthorityINPC.New:
                        if (origin == AuthorityINPC.New)
                        {
                            localProject();
                        }
                        break;
                    default:
                        this.ThrowHard<NotSupportedException>(
                            $"The {authority.Authority.ToFullKey()} case is not supported.");
                        break;
                }

                void localProject()
                {
                    // Matching the winning authority does not make a nested request the first entrant.
                    if (!notification.ProjectionStarted)
                    {
                        notification.ProjectionStarted = true;
                        OnPropertyChanged(notification.Sender, notification.Args);
                    }
                }
            }
        }

        /// <summary>
        /// Claims raw arguments and publishes each surface once within the current property epoch.
        /// </summary>
        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
        {
            switch (eUnk)
            {
                case PlatformPropertyChangedEventArgs:
                    // This notification has completed its round trip.
                    break;
                default:
                    var authority = Authority[eUnk.PropertyName ?? string.Empty];
                    bool initializeContext = authority.IsZero();

                    using (authority.RequestAuthority(AuthorityINPC.New))
                    {
                        var notification = GetNotification(authority, initializeContext, sender, eUnk);
                        // Also admit direct calls to this overload as an already-started projection.
                        notification.ProjectionStarted = true;
                        switch (authority.Authority)
                        {
                            case AuthorityINPC.Native:
                                // The winning native entry already raised MAUI's event.
                                PublishPropertyChanged(notification);
                                break;
                            case AuthorityINPC.New:
                                if (!notification.NativePublished)
                                {
                                    // Record admission before synchronous native subscribers can reenter.
                                    notification.NativePublished = true;
                                    base.OnPropertyChanged(notification.Args.PropertyName);
                                }
                                PublishPropertyChanged(notification);
                                break;
                            default:
                                this.ThrowHard<NotSupportedException>(
                                    $"The {authority.Authority.ToFullKey()} case is not supported.");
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

        /// <summary>
        /// Publishes once after the winning authority has qualified the notification path.
        /// </summary>
        private void PublishPropertyChanged(PropertyChangeNotification notification)
        {
            if (!notification.PciPublished)
            {
                notification.PciPublished = true;
                switch (notification.Args)
                {
                    case PortablePropertyChangedEventArgs e:
                        PropertyChanged?.Invoke(notification.Sender, e);
                        break;
                    default:
                        PropertyChanged?.Invoke(notification.Sender,
                            new PlatformPropertyChangedEventArgs(this, notification.Args));
                        break;
                }
            }
        }

        private const string NotificationContextKey = nameof(OPTMappableView) + ".Notification";

        private static PropertyChangeNotification GetNotification(
            AuthorityEpochProvider<AuthorityINPC> authority, bool initializeContext,
            object? sender, PropertyChangedEventArgs args)
        {
            if (initializeContext)
            {
                authority[NotificationContextKey] = new PropertyChangeNotification(sender, args);
            }

            return (PropertyChangeNotification)authority[NotificationContextKey];
        }

        /// <summary>
        /// Retains the initiating payload and publication state for one synchronous property epoch.
        /// </summary>
        private sealed class PropertyChangeNotification
        {
            /// <summary>
            /// Captures the original sender and arguments before virtual projection runs.
            /// </summary>
            public PropertyChangeNotification(object? sender, PropertyChangedEventArgs args)
            {
                Sender = sender;
                Args = args;
            }

            /// <summary>
            /// Preserves the initiating event sender across native callbacks.
            /// </summary>
            public object? Sender { get; }

            /// <summary>
            /// Preserves the initiating arguments for PCI publication.
            /// </summary>
            public PropertyChangedEventArgs Args { get; }

            /// <summary>
            /// Prevents another winning-side participant from starting the same projection again.
            /// </summary>
            public bool ProjectionStarted { get; set; }

            /// <summary>
            /// Records native delivery or admission before invoking synchronous native subscribers.
            /// </summary>
            public bool NativePublished { get; set; }

            /// <summary>
            /// Prevents reentrant PCI publication during the same property epoch.
            /// </summary>
            public bool PciPublished { get; set; }
        }

        AuthorityDictionary<AuthorityINPC> Authority { get; } = new();
    }
}
