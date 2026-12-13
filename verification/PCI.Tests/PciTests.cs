using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using IVSoftware.OnePage.Maui;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Common;

[assembly: DoNotParallelize]

namespace IVSoftware.OnePage.Maui.Mappable.Verification;

/// <summary>
/// Checks the production adapter source against real handler-free MAUI controls.
/// </summary>
[TestClass]
public sealed class PciTests
{
    /// <summary>
    /// Both entry points retain one portable owner and share its model node.
    /// </summary>
    [TestMethod]
    public void BilateralConstructionPreservesOneOwnerAndXop()
    {
        var previews = 0;
        Framework.PreviewType += Preview;
        try
        {
            var platformFirst = new OPMappable();
            Assert.AreEqual(0, previews, "The existing platform must bypass discovery.");
            AssertPair(platformFirst);

            var portableFirst = new OPMappableImpl();
            Assert.AreEqual(1, previews);
            Assert.IsInstanceOfType<OPMappable>(portableFirst.PlatformContext);
            var platform = (OPMappable)portableFirst.PlatformContext;
            Assert.AreSame(portableFirst, platform.PortableContext);
            AssertPair(platform);
            Assert.AreNotSame(platformFirst.XOP, platform.XOP);
        }
        finally
        {
            Framework.PreviewType -= Preview;
        }

        void Preview(object? sender, PreviewTypeEventArgs e)
        {
            previews++;
            e.BestUI = typeof(OPMappable);
        }
    }

    /// <summary>
    /// The string helper supplies raw BCL arguments for the platform overload to claim.
    /// </summary>
    [TestMethod]
    public void LocalHelperIsUnclaimedUntilTheTwoArgumentPipeline()
    {
        var platform = new Probe();
        platform.Incoming.Clear();
        var events = new List<PropertyChangedEventArgs>();
        ((INotifyPropertyChanged)platform).PropertyChanged += (_, e) => events.Add(e);

        platform.EmitLocal("Local");

        Assert.HasCount(1, platform.Incoming);
        Assert.AreEqual(typeof(PropertyChangedEventArgs), platform.Incoming[0].GetType());
        Assert.HasCount(1, events);
        Assert.IsInstanceOfType<PlatformPropertyChangedEventArgs>(events[0]);
    }

    /// <summary>
    /// Native and portable changes cross the pair once and keep the sender and marked arguments.
    /// </summary>
    [TestMethod]
    public void NativeAndPortableChangesCrossOnceWithoutEcho()
    {
        var platform = new OPMappable();
        var portable = platform.PortableContext.PortableContext;
        var appModel = new object();
        platform.BindingContext = appModel;
        var nativeEvents = new List<PropertyChangedEventArgs>();
        var platformEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var portableEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        ((ContentView)platform).PropertyChanged += (_, e) => nativeEvents.Add(e);
        ((INotifyPropertyChanged)platform).PropertyChanged += (sender, e) => platformEvents.Add((sender, e));
        portable.PropertyChanged += (sender, e) => portableEvents.Add((sender, e));
        portable.PlatformContext = platform;
        ((IOnePagePlatformContext)platform).PortableContext = portable;

        platform.AutomationId = "Native";
        platform.OnePageId = TestId.Component;

        var native = platformEvents.Where(e => e.Args.PropertyName == nameof(platform.AutomationId)).ToArray();
        var forwardedNative = portableEvents.Where(e => e.Args.PropertyName == nameof(platform.AutomationId)).ToArray();
        Assert.HasCount(1, native);
        Assert.HasCount(1, forwardedNative);
        Assert.IsInstanceOfType<PlatformPropertyChangedEventArgs>(native[0].Args);
        Assert.AreSame(platform, native[0].Sender);
        Assert.AreSame(native[0].Sender, forwardedNative[0].Sender);
        Assert.AreSame(native[0].Args, forwardedNative[0].Args);
        Assert.HasCount(1, nativeEvents.Where(e => e.PropertyName == nameof(platform.AutomationId)).ToArray());

        var logical = platformEvents.Where(e => e.Args.PropertyName == nameof(platform.OnePageId)).ToArray();
        var forwardedLogical = portableEvents.Where(e => e.Args.PropertyName == nameof(platform.OnePageId)).ToArray();
        Assert.HasCount(1, logical);
        Assert.HasCount(1, forwardedLogical);
        Assert.IsInstanceOfType<PortablePropertyChangedEventArgs>(logical[0].Args);
        Assert.AreSame(portable, logical[0].Sender);
        Assert.AreSame(logical[0].Sender, forwardedLogical[0].Sender);
        Assert.AreSame(logical[0].Args, forwardedLogical[0].Args);
        Assert.AreSame(appModel, platform.BindingContext);
    }

    /// <summary>
    /// Existing opposite markers retain their arguments while same-origin markers stop.
    /// </summary>
    [TestMethod]
    public void PlatformClaimsRawForwardsPortableAndStopsPlatformMarkers()
    {
        var platform = new Probe();
        var sender = new object();
        var raw = new PropertyChangedEventArgs("Raw");
        var incoming = new PortablePropertyChangedEventArgs(sender, "Portable");
        var returning = new PlatformPropertyChangedEventArgs(sender, "Returning");
        var events = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        ((INotifyPropertyChanged)platform).PropertyChanged += (origin, e) => events.Add((origin, e));

        platform.Emit(sender, raw);
        platform.Emit(sender, incoming);
        platform.Emit(sender, returning);

        Assert.HasCount(2, events);
        Assert.IsInstanceOfType<PlatformPropertyChangedEventArgs>(events[0].Args);
        Assert.AreEqual(raw.PropertyName, events[0].Args.PropertyName);
        Assert.AreSame(sender, events[0].Sender);
        Assert.AreSame(sender, events[1].Sender);
        Assert.AreSame(incoming, events[1].Args);
    }

    /// <summary>
    /// Reassigning another portable owner leaves both existing pairs intact.
    /// </summary>
    [TestMethod]
    public void ForeignOwnerIsRejectedWithoutChangingEitherPair()
    {
        var first = new OPMappable();
        var second = new OPMappable();
        var firstOwner = first.PortableContext;
        var secondOwner = second.PortableContext;

        Assert.ThrowsExactly<EUDContractException>(() =>
            ((IOnePagePlatformContext)first).PortableContext = secondOwner.PortableContext);

        Assert.AreSame(firstOwner, first.PortableContext);
        Assert.AreSame(secondOwner, second.PortableContext);
        AssertPair(first);
        AssertPair(second);
    }

    private static void AssertPair(OPMappable platform)
    {
        var portable = platform.PortableContext.PortableContext;
        Assert.AreSame(platform, platform.PlatformContext);
        Assert.AreSame(platform, portable.PlatformContext);
        Assert.AreSame(portable, ((IOnePagePlatformContext)platform).PortableContext);
        Assert.AreSame(portable, ((IOnePageMappable)platform).PortableContext);
        Assert.AreSame(portable.XOP, platform.XOP);
        Assert.AreSame(portable.OnePageId, platform.OnePageId);
    }

    private enum TestId { Component }

    private sealed class Probe : OPMappable
    {
        public List<PropertyChangedEventArgs> Incoming { get; } = new();
        public void EmitLocal(string propertyName) => OnPropertyChanged(propertyName);
        public void Emit(object sender, PropertyChangedEventArgs e) => OnPropertyChanged(sender, e);

        protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            Incoming.Add(e);
            base.OnPropertyChanged(sender, e);
        }
    }
}
