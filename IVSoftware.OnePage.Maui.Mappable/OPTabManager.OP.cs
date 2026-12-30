using IVSoftware.OnePage.Portable.Interface.Framework;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui.Mappable;

/// <summary>
/// Connects MAUI to the portable tab manager.
/// </summary>
[Agent(AgentGuidance.ExplicitlyNotApproved)]
public partial class OPTabManager : View, IOnePagePlatformContext
{
    /// <summary>
    /// Creates the portable peer around this platform endpoint.
    /// </summary>
    public OPTabManager()
    {
        Framework.FrameworkEventRaised += OnFrameworkEvent;
        PortableContext = new OPTabManagerImpl(this);
    }

    /// <summary>
    /// Retains the supplied portable peer.
    /// </summary>
    public OPTabManager(IOnePagePortableContext portable)
    {
        Framework.FrameworkEventRaised += OnFrameworkEvent;
        ((IOnePagePlatformContext)this).PortableContext = portable;
    }

    /// <summary>
    /// Tracks initialization of the retained portable manager.
    /// </summary>
    public Task Ready => ((IOnePageMappable)PortableContext).Ready;

    /// <summary>
    /// Reports the shared contract used for peer discovery.
    /// </summary>
    public Type? DerivedOnePageInterface => ((IOnePageMappable)PortableContext).DerivedOnePageInterface;

    /// <summary>
    /// Retains the portable owner and completes the reciprocal attachment.
    /// </summary>
    public OPTabManagerImpl PortableContext
    {
        get => _portableContext!;
        private set
        {
            if (ReferenceEquals(_portableContext, value))
            {
                return;
            }

            IOnePagePortableContext portable = value;
            if (_portableContext is not null ||
                (portable.PlatformContext is { } platform && !ReferenceEquals(platform, this)))
            {
                throw new InvalidOperationException("A OnePage peer is already attached.");
            }

            _portableContext = value;
            portable.PropertyChanged += OnPortablePropertyChanged;
            portable.PlatformContext = this;
            InitializeComponent();
            _isPlatformComponentInitialized = true;
            OnPropertyChanged();
            NotifyPlatformComponentCreated();
        }
    }
    private OPTabManagerImpl? _portableContext;

    IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext;

    IOnePagePortableContext IOnePagePlatformContext.PortableContext
    {
        get => PortableContext;
        set
        {
            if (value is not OPTabManagerImpl portable)
            {
                throw new ArgumentException("Expected the matching OPTabManagerImpl portable peer.", nameof(value));
            }

            PortableContext = portable;
        }
    }

    /// <summary>
    /// Identifies this view as the native endpoint.
    /// </summary>
    public IOnePagePlatformContext PlatformContext => this;

    private void InitializeComponent()
    {
        // Initialize event-to-eventCommand mappings here.
    }

    /// <summary>
    /// Records bindable authority while updating the property.
    /// </summary>
    public new void SetValue(BindableProperty property, object? value)
    {
        var auth = PortableContext.PCIAuthorities[property.PropertyName ?? string.Empty];
        using (auth.RequestAuthority(Provenance.Bindable))
        {
            base.SetValue(property, value);
        }
    }

    /// <summary>
    /// Records bindable authority while updating a keyed property.
    /// </summary>
    public new void SetValue(BindablePropertyKey propertyKey, object? value)
    {
        var auth = PortableContext.PCIAuthorities[propertyKey.BindableProperty.PropertyName ?? string.Empty];
        using (auth.RequestAuthority(Provenance.Bindable))
        {
            base.SetValue(propertyKey, value);
        }
    }

    /// <summary>
    /// Exposes the manager identity to MAUI bindings.
    /// </summary>
    public static readonly BindableProperty OnePageIdProperty =
        BindableProperty.Create(
            nameof(OnePageId),
            typeof(Enum),
            typeof(OPTabManager),
            default(Enum));

    /// <summary>
    /// Shares the portable manager's identity.
    /// </summary>
    public Enum OnePageId
    {
        get => PortableContext.OnePageId;
        set => PortableContext.OnePageId = value;
    }

    /// <summary>
    /// Exposes the portable manager's retained XML node.
    /// </summary>
    public XElement XOP => PortableContext.XOP;

    /// <summary>
    /// Forwards parent changes to the portable manager.
    /// </summary>
    public XElement PXOP
    {
        get => PortableContext.PXOP;
        set => PortableContext.PXOP = value;
    }

    IOnePageDualKeyLookup? IOnePageMappable.DKL => ((IOnePageMappable)PortableContext).DKL;

    /// <summary>
    /// Replays pending native notifications after reciprocal peer attachment.
    /// </summary>
    protected virtual void OnPortableContextChanged()
    {
        if (_portableContext is not null)
        {
            if (_offlineQueue?.DequeueAllAndDispose(onDispose: () => _offlineQueue = null) is { } offlineQueue)
            {
                while (offlineQueue.TryDequeue(out var e))
                {
                    OnPropertyChanged(e.PropertyName);
                }
            }
        }
    }
    private PCIOfflineQueue? _offlineQueue;

    private void OnFrameworkEvent(object? sender, EventArgs eUnk)
    {
        switch (eUnk)
        {
            case PreviewTypeEventArgs e:
                if (e.BestPlatformContext is null && !e.Handled)
                {
                    switch (e.BestDerivedOnePageInterface.Name)
                    {
                        default:
                            break;
                    }
                }
                break;
        }
    }

    #region P L A T F O R M    C O M P O N E N T    V I A B I L I T Y
    /// <summary>
    /// Announces each initialized native component to the attached portable peer and other listeners.
    /// </summary>
    public event EventHandler? PlatformComponentCreated;

    /// <summary>
    /// Publishes native availability when a handler supplies its platform component.
    /// </summary>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        NotifyPlatformComponentCreated();
    }

    /// <summary>
    /// Completes native setup before notifying lifecycle observers.
    /// </summary>
    protected virtual void OnPlatformComponentCreated(EventArgs e)
    {
        PlatformComponentCreated?.Invoke(this, e);
    }

    private void NotifyPlatformComponentCreated()
    {
        if (Handler?.PlatformView is { } platformComponent)
        {
            if (_isPlatformComponentInitialized &&
                !ReferenceEquals(_createdPlatformComponent, platformComponent))
            {
                _createdPlatformComponent = platformComponent;
                OnPlatformComponentCreated(EventArgs.Empty);
            }
        }
        else
        {
            // A retained peer can acquire another native lifetime after disconnection.
            _createdPlatformComponent = null;
        }
    }
    private bool _isPlatformComponentInitialized;
    private object? _createdPlatformComponent;
    #endregion P L A T F O R M    C O M P O N E N T    V I A B I L I T Y

    private void OnPortablePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (ReferenceEquals(sender, PortableContext))
        {
            OnPropertyChanged(sender, e);
        }
    }

    /// <summary>
    /// Publishes native changes under the portable peer's shared authority.
    /// </summary>
    [Canonical("MAUI ONLY: Override the MAUI native property change stream. Request native authority")]
    protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        if (this.HandleMauiNativePropertyChange(
                propertyName,
                base.OnPropertyChanged,
                OnPropertyChanged) == HandleMauiNativePropertyResult.Offline)
        {
            (_offlineQueue ??= new PCIOfflineQueue()).Enqueue(propertyName);
        }
    }

    /// <summary>
    /// Projects the winning change and publishes it through MAUI.
    /// </summary>
    [Canonical("All INPCs pass through here regardless of provenance.")]
    protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        var auth = PortableContext.PCIAuthorities[e.PropertyName ?? string.Empty];

        this.UpdateTwoWayBinding(auth.Authority, e.PropertyName);

        using (auth.RequestAuthority(Provenance.Platform))
        {
            // Add component-specific projection here, under the current authority.
            switch (e.PropertyName)
            {
                case nameof(PortableContext):
                    OnPortableContextChanged();
                    break;
            }
            base.OnPropertyChanged(e.PropertyName);
        }
    }
}
