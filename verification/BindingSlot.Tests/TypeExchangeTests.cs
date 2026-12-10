using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using IVSoftware.OnePage.Maui.Views;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.OnePage.Portable.Views;
using Microsoft.Maui.Dispatching;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.BindingSlots;

[TestClass]
public sealed class TypeExchangeTests
{
    private IDispatcherProvider? _previousDispatcher;

    [TestInitialize]
    public void Initialize()
    {
        _previousDispatcher = DispatcherProvider.Current;
        DispatcherProvider.SetCurrent(new InlineDispatcher());
    }

    [TestCleanup]
    public void Cleanup() => DispatcherProvider.SetCurrent(_previousDispatcher!);

    [TestMethod]
    public void NativeTextReachesPortableReactionAndPublishesOnce()
    {
        var view = new StatusLabel();
        view.CreateNativeComponent();
        Assert.IsFalse(view.Portable.IsVisible);
        Assert.IsFalse(view.IsVisible);
        var texts = ObserveText(view);

        view.Text = "Configured";
        AssertStatus(view, "Configured", true);
        view.Text = "  \t";
        AssertStatus(view, "  \t", false);
        view.Text = "Configured again";
        AssertStatus(view, "Configured again", true);
        view.Text = null;
        AssertStatus(view, null, false);
        CollectionAssert.AreEqual(new string?[] { "Configured", "  \t", "Configured again", null }, texts);
        Assert.AreEqual(4, view.PortableReactions);
        Assert.AreEqual(0, view.ShadowedSetCalls);
    }

    [TestMethod]
    public void PortableTextProjectsToInheritedLabelAndPublishesOnce()
    {
        var view = new StatusLabel();
        view.CreateNativeComponent();
        var texts = ObserveText(view);

        view.Portable.Text = "Portable status";
        AssertStatus(view, "Portable status", true);
        view.Portable.Text = "Portable status";
        view.Portable.Text = string.Empty;
        AssertStatus(view, string.Empty, false);
        CollectionAssert.AreEqual(new[] { "Portable status", string.Empty }, texts);
        Assert.AreEqual(2, view.PortableReactions);
    }

    [TestMethod]
    public void BindingUpdatesAndExplicitBindableWritesReachPortableText()
    {
        var view = new StatusLabel();
        view.CreateNativeComponent();
        var source = new StatusSource();
        view.BindingContext = source;
        BindableObject native = view;
        native.SetBinding(Label.TextProperty, new Binding(nameof(StatusSource.Text), BindingMode.TwoWay));
        var texts = ObserveText(view);

        source.Text = "Configuration changed";
        AssertStatus(view, source.Text, true);
        Assert.AreEqual(0, view.ShadowedSetCalls);
        view.SetValue(Label.TextProperty, "Explicit slot");
        AssertStatus(view, "Explicit slot", true);
        Assert.AreEqual("Explicit slot", source.Text);
        view.Portable.Text = "Portable reverse";
        AssertStatus(view, "Portable reverse", true);
        Assert.AreEqual("Portable reverse", source.Text);
        source.Text = string.Empty;
        AssertStatus(view, string.Empty, false);
        CollectionAssert.AreEqual(new[] { "Configuration changed", "Explicit slot", "Portable reverse", string.Empty }, texts);
        Assert.AreSame(source, view.BindingContext);
    }

    [TestMethod]
    public void NativeRecreationReprojectsPortableVisibility()
    {
        var view = new StatusLabel();
        Assert.IsTrue(view.IsVisible, "MAUI begins visible before the portable lifecycle projection.");
        view.CreateNativeComponent();
        Assert.IsFalse(view.IsVisible);
        view.Portable.Text = "Retained status";
        view.CreateNativeComponent();
        AssertStatus(view, "Retained status", true);
    }

    private static List<string?> ObserveText(StatusLabel view)
    {
        var values = new List<string?>();
        view.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Label.Text)) values.Add(view.Text);
        };
        return values;
    }

    private static void AssertStatus(StatusLabel view, string? text, bool visible)
    {
        Assert.AreEqual(text, view.Text);
        Assert.AreEqual(text, view.Portable.Text);
        Assert.AreEqual(text, view.GetValue(Label.TextProperty));
        Assert.AreEqual(visible, view.Portable.IsVisible);
        Assert.AreEqual(visible, view.IsVisible);
        Assert.AreEqual(visible, view.GetValue(VisualElement.IsVisibleProperty));
    }

    // Mirrors the production status bar's unchanged notification wiring, using a real Label
    // and the actual portable status implementation. No native handler is manufactured.
    private sealed class StatusLabel : Label, IOnePagePlatformContext, IOnePageStatusBarTEA
    {
        public StatusLabel()
        {
            Portable = new StatusPeer(this);
            Portable.PropertyChanged += OnPortablePropertyChanged;
        }

        public StatusPeer Portable { get; }
        public int PortableReactions => Portable.Reactions;
        public int ShadowedSetCalls { get; private set; }
        public event EventHandler? PlatformComponentCreated;
        public void CreateNativeComponent() => PlatformComponentCreated?.Invoke(this, EventArgs.Empty);

        IOnePagePortableContext IOnePagePlatformContext.PortableContext
        {
            get => Portable;
            set => Assert.AreSame(Portable, value);
        }

        public new void SetValue(BindableProperty property, object? value)
        {
            ShadowedSetCalls++;
            using (Portable.PCIAuthorities[property.PropertyName].RequestAuthority(Provenance.Bindable))
            {
                base.SetValue(property, value);
            }
        }

        protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            this.HandleMauiNativePropertyChange(propertyName, base.OnPropertyChanged, Project);

        private void OnPortablePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (ReferenceEquals(sender, Portable)) Project(sender, e);
        }

        private void Project(object? sender, PropertyChangedEventArgs e)
        {
            var auth = Portable.PCIAuthorities[e.PropertyName ?? string.Empty];
            this.UpdateTwoWayBinding(auth.Authority, e.PropertyName);
            using (auth.RequestAuthority(Provenance.Platform))
            {
                base.OnPropertyChanged(e.PropertyName);
            }
        }
    }

    private sealed class StatusPeer(IOnePagePlatformContext platform) : OPStatusBarImpl(platform)
    {
        public int Reactions { get; private set; }

        protected override void OnTextChanged(EventArgs e)
        {
            Reactions++;
            base.OnTextChanged(e);
        }
    }

    private sealed class StatusSource : INotifyPropertyChanged
    {
        public string Text
        {
            get => _text;
            set
            {
                if (_text == value) return;
                _text = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
            }
        }
        private string _text = string.Empty;
        public event PropertyChangedEventHandler? PropertyChanged;
    }

    private sealed class InlineDispatcher : IDispatcherProvider, IDispatcher
    {
        public IDispatcher GetForCurrentThread() => this;
        public bool IsDispatchRequired => false;
        public bool Dispatch(Action action) { action(); return true; }
        public bool DispatchDelayed(TimeSpan delay, Action action) => false;
        public IDispatcherTimer CreateTimer() => throw new NotSupportedException("No timers are used in these checks.");
    }
}
