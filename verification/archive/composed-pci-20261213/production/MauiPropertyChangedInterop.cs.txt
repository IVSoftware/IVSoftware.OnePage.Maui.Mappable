using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Maui.Mappable.Enums;
using IVSoftware.OnePage.Maui.Mappable.Util;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IVSoftware.OnePage.Maui.Mappable;

/// <summary>
/// Coordinates one MAUI control's portable attachment and synchronous PCI notification epochs.
/// </summary>
/// <remarks>
/// Retain one instance per control. The host is a MAUI BindableObject implementing
/// IMauiPropertyChangedInterop. Callbacks bridge its protected native raiser and virtual
/// projection handler; component-specific value conversion remains with that handler.
/// </remarks>
public sealed class MauiPropertyChangedInterop
{
    /// <summary>
    /// Connects the native event and retains the host's native-raising and projection callbacks.
    /// </summary>
    public MauiPropertyChangedInterop(IMauiPropertyChangedInterop host,
        Action<string?> raiseNative, PropertyChangedEventHandler project)
    {
        _host = host;
        _raiseNative = raiseNative;
        _project = project;
        ((BindableObject)host).PropertyChanged += OnBaseClassPropertyChanged;
    }

    private readonly IMauiPropertyChangedInterop _host;
    private readonly Action<string?> _raiseNative;
    private readonly PropertyChangedEventHandler _project;

    /// <summary>
    /// Exposes the single portable owner retained by Attach.
    /// </summary>
    public IOnePagePortableContext PortableContext => _portableContext!;
    private IOnePagePortableContext? _portableContext;

    /// <summary>
    /// Wires the reciprocal pair without publishing the host's PortableContext change.
    /// </summary>
    public void Attach(IOnePagePortableContext portable)
    {
        if (portable is not null)
        {
            if ((_portableContext is null || ReferenceEquals(_portableContext, portable)) &&
                (portable.PlatformContext is null || ReferenceEquals(portable.PlatformContext, _host)))
            {
                bool changed = !ReferenceEquals(_portableContext, portable);
                if (changed)
                {
                    _portableContext = portable;
                    portable.PropertyChanged += OnPortableContextPropertyChanged;
                }

                if (!ReferenceEquals(portable.PlatformContext, _host))
                {
                    portable.PlatformContext = _host;
                }
            }
            else
            {
                _host.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
            }
        }
        else
        {
            _host.ThrowHard<ArgumentNullException>("The portable context must supply a portable peer.");
        }
    }

    private void OnBaseClassPropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        DispatchPropertyChanged(sender, e, AuthorityINPC.Native);

    private void OnPortableContextPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e)
        {
            case PlatformPropertyChangedEventArgs:
                break;
            default:
                DispatchPropertyChanged(sender, e, AuthorityINPC.New);
                break;
        }
    }

    /// <summary>
    /// Enters a local change with raw arguments before the host's virtual projection runs.
    /// </summary>
    public void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        DispatchPropertyChanged(_host, new PropertyChangedEventArgs(propertyName), AuthorityINPC.New);

    private void DispatchPropertyChanged(object? sender, PropertyChangedEventArgs e, AuthorityINPC origin)
    {
        var authority = Authority[e.PropertyName ?? string.Empty];
        bool initializeContext = authority.IsZero();
        // Read before checkout so this request cannot count itself as a previous visit.
        bool alreadyParticipating = authority.HasRequestedAuthority(origin);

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
                    if (origin == AuthorityINPC.Native && !alreadyParticipating)
                    {
                        _project(notification.Sender, notification.Args);
                    }
                    break;
                case AuthorityINPC.New:
                    if (origin == AuthorityINPC.New && !alreadyParticipating)
                    {
                        _project(notification.Sender, notification.Args);
                    }
                    break;
                default:
                    _host.ThrowHard<NotSupportedException>(
                        $"The {authority.Authority.ToFullKey()} case is not supported.");
                    break;
            }
        }
    }

    /// <summary>
    /// Completes the host's projection through the winning authority and once-per-surface publication.
    /// </summary>
    public void OnPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        switch (args)
        {
            case PlatformPropertyChangedEventArgs:
                break;
            default:
                var authority = Authority[args.PropertyName ?? string.Empty];
                bool initializeContext = authority.IsZero();

                using (authority.RequestAuthority(AuthorityINPC.New))
                {
                    var notification = GetNotification(authority, initializeContext, sender, args);
                    switch (authority.Authority)
                    {
                        case AuthorityINPC.Native:
                            PublishPropertyChanged(notification);
                            break;
                        case AuthorityINPC.New:
                            if (!notification.NativePublished)
                            {
                                notification.NativePublished = true;
                                _raiseNative(notification.Args.PropertyName);
                            }
                            PublishPropertyChanged(notification);
                            break;
                        default:
                            _host.ThrowHard<NotSupportedException>(
                                $"The {authority.Authority.ToFullKey()} case is not supported.");
                            break;
                    }
                }
                break;
        }
    }

    private void PublishPropertyChanged(PropertyChangeNotification notification)
    {
        if (!notification.PciPublished)
        {
            notification.PciPublished = true;
            if (notification.Args is not PortablePropertyChangedEventArgs)
            {
                notification.Args = new PlatformPropertyChangedEventArgs(_host, notification.Args);
            }
            _host.PublishPropertyChanged(notification);
        }
    }

    private const string NotificationContextKey = nameof(MauiPropertyChangedInterop) + ".Notification";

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

    private AuthorityDictionary<AuthorityINPC> Authority { get; } = new();
}
