using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.OnePage.Portable.NavSearchBar;
using IVSoftware.Portable;
using IVSoftware.Portable.SQLiteMarkdown;
using IVSoftware.Portable.SQLiteMarkdown.Collections;
using IVSoftware.Portable.SQLiteMarkdown.Common;
using MappableSynchronization.Generated;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.BindingSlots;

/// <summary>
/// Exercises synchronization inherited by a literal expansion of the unchanged canonical opportable snippet.
/// </summary>
[TestClass]
public sealed class MappableSynchronizationTests
{
    [TestMethod]
    public void BlankSnippetSubclassInheritsBidirectionalExchangeWithoutAnOverride()
    {
        var owner = new BlankOwner();
        var source = new TextObject { Input = "initial source" };
        var target = new TextObject { Input = "old target" };
        using var exchange = owner.Link(source, target);
        Assert.AreEqual("initial source", target.Input);
        Assert.AreEqual(2, target.Writes);

        source.Input = "source update";
        Assert.AreEqual("source update", target.Input);
        target.Input = "target update";
        Assert.AreEqual("target update", source.Input);
        Assert.AreEqual(3, source.Writes);
        Assert.AreEqual(4, target.Writes);
        target.Input = "target update";
        Assert.AreEqual(3, source.Writes);
        Assert.AreEqual(4, target.Writes);
    }

    [TestMethod]
    public void UnrelatedNotificationsDoNotOverwriteTextAndAllPropertiesRefreshDoes()
    {
        var owner = new BlankOwner();
        var source = new TextObject();
        var target = new TextObject();
        using var exchange = owner.Link(source, target);
        source.SetSilently("pending");
        source.Raise("OtherProperty");
        Assert.AreEqual(string.Empty, target.Input);
        source.Raise(null);
        Assert.AreEqual("pending", target.Input);
        target.SetSilently("target refresh");
        target.Raise(string.Empty);
        Assert.AreEqual("target refresh", source.Input);
    }

    [TestMethod]
    public void DisposingOrReplacingAnExchangeReleasesBothOldEndpoints()
    {
        var owner = new BlankOwner();
        var first = new TextObject();
        var second = new TextObject { Input = "replacement" };
        var target = new TextObject();
        var old = owner.Link(first, target);
        old.Dispose();
        old.Dispose();
        using var current = owner.Link(second, target);
        first.Input = "obsolete";
        Assert.AreEqual("replacement", target.Input);
        target.Input = "current target";
        Assert.AreEqual("current target", second.Input);
        Assert.AreEqual("obsolete", first.Input);
        current.Dispose();
        second.Input = "after disposal";
        Assert.AreEqual("current target", target.Input);
    }

    [TestMethod]
    public void ReceivingSetterNormalizationSettlesWithoutAFeedbackLoop()
    {
        var owner = new BlankOwner();
        var source = new TextObject { Normalize = value => value.Trim() };
        var target = new TextObject();
        using var exchange = owner.Link(source, target);
        target.Input = "  accepted  ";
        Assert.AreEqual("accepted", source.Input);
        Assert.AreEqual("accepted", target.Input);
        Assert.AreEqual(1, source.Writes);
        Assert.AreEqual(2, target.Writes);
    }

    [TestMethod]
    public void BaseDiscoversGenericTeaThroughAnInheritedPortableInterface()
    {
        var platform = new PlainPlatform();
        var owner = new ValueOwner(platform);
        platform.PortableContext = owner;
        using (owner.PCIAuthorities[nameof(IValue.Value)].RequestAuthority(Provenance.Native))
        {
            platform.Value = "native value";
            Assert.IsTrue(owner.SynchronizePlatformProperty(platform, nameof(IValue.Value), Provenance.Native,
                _ => throw new AssertFailedException("HasNativeBinding=false must not require a native slot.")));
            Assert.AreEqual("native value", owner.Value);
            Assert.IsFalse(owner.SynchronizePlatformProperty(platform, nameof(IValue.Value), Provenance.Native, _ => false));
        }
        using (owner.PCIAuthorities[nameof(IValue.Value)].RequestAuthority(Provenance.Portable))
        {
            owner.Value = "portable value";
            Assert.IsTrue(owner.SynchronizePlatformProperty(platform, nameof(IValue.Value), Provenance.Portable, _ => false));
            Assert.AreEqual("portable value", platform.Value);
        }
    }

    [TestMethod]
    public void BaseRejectsAPlatformOutsideItsAttachedPair()
    {
        var attached = new PlainPlatform();
        var unrelated = new PlainPlatform { Value = "unrelated" };
        var owner = new ValueOwner(attached);
        attached.PortableContext = owner;
        Assert.IsFalse(owner.SynchronizePlatformProperty(unrelated, nameof(IValue.Value), Provenance.Native, _ => false));
        Assert.AreEqual(string.Empty, owner.Value);
    }

    [TestMethod]
    public async Task NavSearchBarExchangesWithTheCurrentSourceInBothDirections()
    {
        var first = new ObservableQueryFilterSource<StringWrapper>();
        var second = new ObservableQueryFilterSource<StringWrapper>();
        var bar = new OPNavSearchBarImpl { ItemsSource = first };
        first.InputText = "source input";
        Assert.AreEqual(first.InputText, bar.SearchEntry.Text);
        bar.SearchEntry.Text = "entry input";
        Assert.AreEqual("entry input", first.InputText);
        bar.ItemsSource = second;
        Assert.AreEqual(second.InputText, bar.SearchEntry.Text);
        first.InputText = "obsolete source";
        Assert.AreEqual(second.InputText, bar.SearchEntry.Text);
        second.InputText = "current source";
        Assert.AreEqual("current source", bar.SearchEntry.Text);
        bar.Clear();
        Assert.AreEqual(second.InputText, bar.SearchEntry.Text);
        bar.ItemsSource = null;
        second.InputText = "detached source";
        Assert.AreNotEqual(second.InputText, bar.SearchEntry.Text);
        await first;
        await second;
    }

    [TestMethod]
    public async Task NavSearchBarRetainsItsSourceConfigurationPolicy()
    {
        var source = new ObservableQueryFilterSource<StringWrapper>();
        var bar = new OPNavSearchBarImpl { Title = "Find things" };
        bar.Configure(NavSearchConfig.FilterOnlyWithMenu);
        bar.ItemsSource = source;
        Assert.AreEqual(QueryFilterConfig.Filter, source.QueryFilterConfig);
        Assert.AreEqual("Find things", source.Title);
        bar.SearchEntry.SettleInterval = TimeSpan.FromMilliseconds(1);
        Assert.AreEqual(TimeSpan.FromMilliseconds(1), source.InputTextSettleInterval);
        bar.SearchEntry.Text = "cable";
        await source;
        bar.Clear();
        Assert.AreEqual(source.InputText, bar.SearchEntry.Text);
        bar.ItemsSource = null;
        // Clear changed state synchronously; it did not request another query to await.
    }

    // The generated parent supplies construction, identity, and the ordinary PCI override.
    private sealed class BlankOwner : OPSynchronizationBlankImpl
    {
        public IDisposable Link(TextObject source, TextObject target) =>
            SynchronizeProperties(source, nameof(source.Input), target, nameof(target.Input));
    }

    private interface IValue { string Value { get; set; } }
    private interface IInheritedValue : IValue { }
    private interface IValueTea : IOnePageTypeExchangeAbstraction
    {
        [OnePageTypeExchangeAbstraction<IInheritedValue>(nameof(IInheritedValue.Value), hasNativeBinding: false)]
        string Value { get; set; }
    }

    private sealed class ValueOwner(IOnePagePlatformContext platform) : OPSynchronizationBlankImpl(platform), IInheritedValue
    {
        public string Value
        {
            get => _value;
            set
            {
                if (_value == value) return;
                _value = value;
                OnPropertyChanged();
            }
        }
        private string _value = string.Empty;
    }

    private sealed class PlainPlatform : IOnePagePlatformContext, IValueTea
    {
        public string Value { get; set; } = string.Empty;
        public IOnePagePortableContext PortableContext { get; set; } = null!;
        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? PlatformComponentCreated;
    }

    private sealed class TextObject : INotifyPropertyChanged
    {
        public Func<string, string> Normalize { get; set; } = value => value;
        public int Writes { get; private set; }
        public string Input
        {
            get => _input;
            set
            {
                value = Normalize(value);
                if (_input == value) return;
                _input = value;
                Writes++;
                Raise(nameof(Input));
            }
        }
        private string _input = string.Empty;
        public void SetSilently(string value) => _input = value;
        public void Raise(string? propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
