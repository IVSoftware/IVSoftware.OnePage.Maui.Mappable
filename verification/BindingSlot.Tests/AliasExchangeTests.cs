using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.NavSearchBar;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using Microsoft.Maui.Dispatching;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.BindingSlots;

[TestClass]
public sealed class AliasExchangeTests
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
    public void NativeTextReachesPortableAliasOnceUnderItsDeclaredAuthority()
    {
        var view = new AliasEntry();
        var native = new List<string?>();
        var portable = new List<string>();
        view.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Entry.Text)) native.Add(view.Text); };
        view.Portable.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(IOnePageSearchTextEntry.SearchText)) return;
            portable.Add(view.Portable.SearchText);
            Assert.AreEqual(Provenance.Native, view.Portable.PCIAuthorities[e.PropertyName].Authority);
            Assert.AreSame(e, view.ForwardedArgs);
            Assert.AreSame(view.Portable, view.ForwardedSender);
        };

        view.Text = "hello";
        view.Text = "hello";
        Assert.AreEqual("hello", view.Portable.SearchText);
        CollectionAssert.AreEqual(new[] { "hello" }, native);
        CollectionAssert.AreEqual(new[] { "hello" }, portable);
        Assert.AreEqual(nameof(IOnePageSearchTextEntry.SearchText), view.ForwardedArgs?.PropertyName);
    }

    [TestMethod]
    public void PortableAliasProjectsNativeTextOnceWithoutRenamingForwardedArguments()
    {
        var view = new AliasEntry();
        var native = new List<string?>();
        PropertyChangedEventArgs? originalArgs = null;
        view.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Entry.Text)) native.Add(view.Text); };
        view.Portable.PropertyChanged += (sender, e) =>
        {
            if (e.PropertyName != nameof(IOnePageSearchTextEntry.SearchText)) return;
            Assert.AreEqual(Provenance.Portable, view.Portable.PCIAuthorities[e.PropertyName].Authority);
            Assert.AreSame(sender, view.ForwardedSender);
            Assert.AreSame(e, view.ForwardedArgs);
            originalArgs = e;
        };

        view.Portable.SearchText = "reverse";
        view.Portable.SearchText = "reverse";
        Assert.AreEqual("reverse", view.Text);
        Assert.AreEqual("reverse", view.GetValue(Entry.TextProperty));
        CollectionAssert.AreEqual(new[] { "reverse" }, native);
        Assert.AreEqual(nameof(IOnePageSearchTextEntry.SearchText), originalArgs?.PropertyName);
    }

    [TestMethod]
    public void PlaceholderAliasWorksInBothDirections()
    {
        var view = new AliasEntry();
        view.Placeholder = "native placeholder";
        Assert.AreEqual("native placeholder", view.Portable.PlaceholderText);
        view.Portable.PlaceholderText = "portable placeholder";
        Assert.AreEqual("portable placeholder", view.Placeholder);
        Assert.AreEqual("portable placeholder", view.GetValue(Entry.PlaceholderProperty));
    }

    [TestMethod]
    public void TwoWayBindingAndNativeSlotWritesPreserveBusinessContextAndPublishOnce()
    {
        var view = new AliasEntry();
        var source = new TextSource();
        view.BindingContext = source;
        BindableObject native = view;
        native.SetBinding(Entry.TextProperty, new Binding(nameof(TextSource.Text), BindingMode.TwoWay));
        var observed = new List<string?>();
        view.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Entry.Text)) observed.Add(view.Text); };

        source.Text = "binding";
        Assert.AreEqual("binding", view.Portable.SearchText);
        view.Portable.SearchText = "portable reverse";
        Assert.AreEqual("portable reverse", source.Text);
        native.SetValue(Entry.TextProperty, "native slot");
        Assert.AreEqual("native slot", source.Text);
        Assert.AreEqual("native slot", view.Portable.SearchText);
        CollectionAssert.AreEqual(new[] { "binding", "portable reverse", "native slot" }, observed);
        Assert.AreSame(source, view.BindingContext);
    }

    [TestMethod]
    public void AliasResolutionRequiresTheAttachedPeerAndTheDeclaredNativeBinding()
    {
        var first = new AliasEntry();
        var second = new AliasEntry();
        var names = first.Portable.GetDeclaredPlatformPropertyExchange(first, nameof(Entry.Text), name => name == nameof(Entry.Text));
        Assert.IsNotNull(names);
        Assert.AreEqual(nameof(Entry.Text), names.Value.Platform);
        Assert.AreEqual(nameof(IOnePageSearchTextEntry.SearchText), names.Value.Portable);
        Assert.IsNull(first.Portable.GetDeclaredPlatformPropertyExchange(first, nameof(Entry.Text), _ => false));
        Assert.IsNull(first.Portable.GetDeclaredPlatformPropertyExchange(second, nameof(Entry.Text), _ => true));
        Assert.IsNull(first.Portable.GetDeclaredPlatformPropertyExchange(first, nameof(Entry.WidthRequest), _ => true));
        Assert.IsFalse(first.Portable.SynchronizePlatformProperty(first, nameof(Entry.Text), Provenance.Native, _ => false));
    }

    [TestMethod]
    public void EqualNativeNamesInDifferentPeersRetainIndependentValuesAndAuthority()
    {
        var first = new AliasEntry();
        var second = new AliasEntry();
        first.Text = "first";
        second.Text = "second";
        Assert.AreEqual("first", first.Portable.SearchText);
        Assert.AreEqual("second", second.Portable.SearchText);
        Assert.AreNotSame(first.Portable.PCIAuthorities[nameof(IOnePageSearchTextEntry.SearchText)],
            second.Portable.PCIAuthorities[nameof(IOnePageSearchTextEntry.SearchText)]);
        first.WidthRequest = 123;
        Assert.AreEqual("first", first.Portable.SearchText);
        Assert.AreEqual("second", second.Portable.SearchText);
    }

    [TestMethod]
    public void UnrelatedNativeNotificationStillForwardsItsOriginalSenderAndArguments()
    {
        var view = new AliasEntry();
        object? portableSender = null;
        PropertyChangedEventArgs? portableArgs = null;
        PropertyChangedEventArgs? nativeArgs = null;
        var count = 0;
        view.Portable.PropertyChanged += (sender, e) =>
        {
            if (e.PropertyName != nameof(Entry.WidthRequest)) return;
            portableSender = sender;
            portableArgs = e;
            count++;
        };
        view.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Entry.WidthRequest)) nativeArgs = e; };
        view.WidthRequest = 129;
        Assert.AreEqual(1, count);
        Assert.AreSame(view, portableSender);
        Assert.AreSame(nativeArgs, portableArgs);
        Assert.AreEqual(nameof(Entry.WidthRequest), portableArgs?.PropertyName);
    }

    // Mirrors the production entry's unchanged scaffold and uses the real inherited Entry slots.
    private sealed class AliasEntry : Entry, IOnePagePlatformContext, IOnePageSearchTextEntryTEA
    {
        public AliasEntry()
        {
            Portable = new OPSearchTextEntryImpl(this);
            Portable.PropertyChanged += OnPortablePropertyChanged;
        }

        public OPSearchTextEntryImpl Portable { get; }
        public object? ForwardedSender { get; private set; }
        public PropertyChangedEventArgs? ForwardedArgs { get; private set; }
        public event EventHandler? PlatformComponentCreated { add { } remove { } }
        IOnePagePortableContext IOnePagePlatformContext.PortableContext
        {
            get => Portable;
            set => Assert.AreSame(Portable, value);
        }

        protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            this.HandleMauiNativePropertyChange(propertyName, base.OnPropertyChanged, Project);

        private void OnPortablePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (ReferenceEquals(sender, Portable)) Project(sender, e);
        }

        private void Project(object? sender, PropertyChangedEventArgs e)
        {
            ForwardedSender = sender;
            ForwardedArgs = e;
            var auth = Portable.PCIAuthorities[e.PropertyName ?? string.Empty];
            this.UpdateTwoWayBinding(auth.Authority, e.PropertyName);
            using (auth.RequestAuthority(Provenance.Platform)) base.OnPropertyChanged(e.PropertyName);
        }
    }

    private sealed class TextSource : INotifyPropertyChanged
    {
        private string _text = string.Empty;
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
        public event PropertyChangedEventHandler? PropertyChanged;
    }

    private sealed class InlineDispatcher : IDispatcherProvider, IDispatcher
    {
        public IDispatcher GetForCurrentThread() => this;
        public bool IsDispatchRequired => false;
        public bool Dispatch(Action action) { action(); return true; }
        public bool DispatchDelayed(TimeSpan delay, Action action) => false;
        public IDispatcherTimer CreateTimer() => throw new NotSupportedException("No timer is used in these checks.");
    }
}
