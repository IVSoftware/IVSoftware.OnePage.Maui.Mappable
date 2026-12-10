using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using Microsoft.Maui.Dispatching;

[assembly: DoNotParallelize]

namespace IVSoftware.OnePage.Maui.Mappable.Verification.BindingSlots;

[TestClass]
public sealed class BindingSlotTests
{
    private IDispatcherProvider? _previousDispatcher;

    [TestInitialize]
    public void InstallTestDispatcher()
    {
        _previousDispatcher = DispatcherProvider.Current;
        DispatcherProvider.SetCurrent(new InlineDispatcher());
    }

    [TestCleanup]
    public void RestoreDispatcher() => DispatcherProvider.SetCurrent(_previousDispatcher!);

    /// <summary>
    /// Real bindings bypass the shadowed setter and still converge through portable-owned state.
    /// </summary>
    [TestMethod]
    [DataRow(BindingMode.OneWay)]
    [DataRow(BindingMode.TwoWay)]
    public void BindingUpdatesReachPortableStateWithAOneWayDefault(BindingMode mode)
    {
        var view = new SlotView();
        var model = new SourceModel { Value = 3 };
        view.BindingContext = model;
        BindableObject native = view;
        var observed = new List<int>();
        native.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SlotView.Count))
            {
                observed.Add((int)native.GetValue(SlotView.CountProperty));
            }
        };

        Assert.AreEqual(BindingMode.OneWay, SlotView.CountProperty.DefaultBindingMode);
        native.SetBinding(SlotView.CountProperty, new Binding(nameof(SourceModel.Value), mode));
        AssertState(3);
        CollectionAssert.AreEqual(new[] { 3 }, observed);
        Assert.AreEqual(0, view.ShadowedSetCalls, "Binding must exercise MAUI's path, not the shadowed setter.");

        model.Value = 7;
        AssertState(7);
        CollectionAssert.AreEqual(new[] { 3, 7 }, observed);

        view.Portable.Count = 11;
        AssertState(11);
        Assert.AreEqual(mode == BindingMode.TwoWay ? 11 : 7, model.Value);
        CollectionAssert.AreEqual(new[] { 3, 7, 11 }, observed);

        view.Portable.Count = 11;
        native.SetValue(SlotView.CountProperty, 11);
        CollectionAssert.AreEqual(new[] { 3, 7, 11 }, observed);
        Assert.AreSame(model, view.BindingContext);
        Assert.AreSame(view, view.Portable.PlatformContext);

        void AssertState(int expected)
        {
            Assert.AreEqual(expected, view.Portable.Count, "The portable field owns the value.");
            Assert.AreEqual(expected, view.Count);
            Assert.AreEqual(expected, (int)native.GetValue(SlotView.CountProperty));
        }
    }

    /// <summary>
    /// An inherited property publishes once even when its CLR getter already matches its native slot.
    /// </summary>
    [TestMethod]
    public void ShadowedSetValuePublishesAnInheritedPropertyWithoutACopy()
    {
        var view = new SlotView();
        BindableObject native = view;
        var heights = new List<double>();
        native.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(view.HeightRequest))
            {
                heights.Add(view.HeightRequest);
            }
        };

        view.SetValue(VisualElement.HeightRequestProperty, 40d);
        Assert.AreEqual(40d, view.HeightRequest);
        Assert.AreEqual(40d, (double)native.GetValue(VisualElement.HeightRequestProperty));
        CollectionAssert.AreEqual(new[] { 40d }, heights);
        Assert.AreEqual(1, view.ShadowedSetCalls);

        view.SetValue(VisualElement.HeightRequestProperty, 40d);
        CollectionAssert.AreEqual(new[] { 40d }, heights);
        native.SetValue(VisualElement.HeightRequestProperty, 50d);
        CollectionAssert.AreEqual(new[] { 40d, 50d }, heights);
        Assert.AreEqual(0, view.Portable.Count);
    }

    /// <summary>
    /// Exercises the existing component wiring with the production Mappable reconciliation helper.
    /// </summary>
    private sealed class SlotView : ContentView, IOnePagePlatformContext
    {
        public SlotView()
        {
            Portable = new PortablePeer(this);
            Portable.PropertyChanged += OnPortablePropertyChanged;
        }

        public PortablePeer Portable { get; }

        public event EventHandler? PlatformComponentCreated;

        IOnePagePortableContext IOnePagePlatformContext.PortableContext
        {
            get => Portable;
            set => Assert.AreSame(Portable, value);
        }

        public static readonly BindableProperty CountProperty = BindableProperty.Create(
            nameof(Count), typeof(int), typeof(SlotView), 0, BindingMode.OneWay);

        public int Count
        {
            get => Portable.Count;
            set => Portable.Count = value;
        }

        public int ShadowedSetCalls { get; private set; }

        public new void SetValue(BindableProperty property, object value)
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

    /// <summary>
    /// Keeps test state in a portable field using the production notification and authority owner.
    /// </summary>
    private sealed class PortablePeer(IOnePagePlatformContext platform) : OPMappableImpl(platform)
    {
        public int Count
        {
            get => _count;
            set
            {
                if (_count != value)
                {
                    _count = value;
                    OnPropertyChanged();
                }
            }
        }
        private int _count;
    }

    private sealed class SourceModel : INotifyPropertyChanged
    {
        public int Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
                }
            }
        }
        private int _value;
        public event PropertyChangedEventHandler? PropertyChanged;
    }

    /// <summary>
    /// Runs managed binding notifications synchronously without a native UI or cross-thread claims.
    /// </summary>
    private sealed class InlineDispatcher : IDispatcherProvider, IDispatcher
    {
        public IDispatcher GetForCurrentThread() => this;
        public bool IsDispatchRequired => false;
        public bool Dispatch(Action action) { action(); return true; }
        public bool DispatchDelayed(TimeSpan delay, Action action) => false;
        public IDispatcherTimer CreateTimer() => throw new NotSupportedException("These binding checks do not create timers.");
    }
}
