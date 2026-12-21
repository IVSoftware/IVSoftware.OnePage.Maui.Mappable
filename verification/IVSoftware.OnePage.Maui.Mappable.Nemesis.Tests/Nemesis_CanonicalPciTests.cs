// Nemesis-owned verification of the canonical opportable/opmaui contract.
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Common;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Disposable;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

/// <summary>
/// Verifies real canonical lateral pairs against the published portable foundation.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; replaces the archived composed-helper prototype bench.
/// - No native handlers are created; this is managed MAUI verification.
/// </remarks>
[TestClass]
public sealed class Nemesis_CanonicalPciTests
{
    [TestMethod]
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public void BothConstructionDirectionsRetainOneOwnerAndDecoupledModel(bool button, bool portableFirst)
    {
        var pair = CreatePair(button, portableFirst);
        var appModel = new object();
        pair.Native.BindingContext = appModel;
        var root = new XElement("model");
        pair.Portable.OnePageId = button ? ComponentId.Button : ComponentId.View;
        pair.Portable.PXOP = root;

        Assert.AreSame<object>(pair.Portable, pair.Platform.PortableContext);
        Assert.AreSame(pair.Platform, pair.Portable.PlatformContext);
        Assert.AreSame(pair.Portable.XOP, pair.Mappable.XOP);
        var binding = pair.Portable.ReverseLookupXBA();
        Assert.IsNotNull(binding);
        Assert.AreSame(binding, pair.Mappable.ReverseLookupXBA());
        Assert.AreSame(root, pair.Portable.XOP.Parent);
        Assert.IsNull(((Element)pair.Native).Parent);
        Assert.IsNull(((Element)pair.Native).Handler);
        Assert.AreSame(appModel, pair.Native.BindingContext);
        Assert.AreNotSame(pair.Portable, appModel);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CountAndColorConvergeWithIndependentNativeStorage(bool button)
    {
        var pair = CreatePair(button, true);
        var states = new List<string>();
        int portableEvents = 0;
        int nativeEvents = 0;
        pair.Portable.PropertyChanged += (_, e) =>
        {
            if (IsValue(e.PropertyName)) portableEvents++;
        };
        pair.Native.PropertyChanged += (_, e) =>
        {
            if (IsValue(e.PropertyName)) nativeEvents++;
        };

        localCapture("initial");
        pair.Values.Count = 7;
        pair.Values.BackgroundColor = unchecked((int)0xFF336699);
        localCapture("portable");
        Assert.AreEqual(0x33 / 255f, ((VisualElement)pair.Native).BackgroundColor.Red, 0.00001f);
        Assert.AreEqual(0x66 / 255f, ((VisualElement)pair.Native).BackgroundColor.Green, 0.00001f);
        Assert.AreEqual(0x99 / 255f, ((VisualElement)pair.Native).BackgroundColor.Blue, 0.00001f);

        pair.Native.SetValue(pair.CountProperty, 11);
        ((VisualElement)pair.Native).BackgroundColor =
            Color.FromInt(unchecked((int)0x804488CC));
        localCapture("native");
        pair.NativeValues.BackgroundColor = unchecked((int)0xFF112233);
        localCapture("platform-contract");

        int portableBefore = portableEvents;
        int nativeBefore = nativeEvents;
        pair.Values.Count = 11;
        pair.Native.SetValue(pair.CountProperty, 11);
        pair.Values.BackgroundColor = unchecked((int)0xFF112233);
        pair.NativeValues.BackgroundColor = unchecked((int)0xFF112233);
        localCapture("same-values");

        const string expected = """
            initial: Count=0/0; ARGB=00000000/00000000
            portable: Count=7/7; ARGB=FF336699/FF336699
            native: Count=11/11; ARGB=804488CC/804488CC
            platform-contract: Count=11/11; ARGB=FF112233/FF112233
            same-values: Count=11/11; ARGB=FF112233/FF112233
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), string.Join("\n", states));
        Assert.AreEqual(portableBefore, portableEvents, "Equal assignments must remain silent.");
        Assert.AreEqual(nativeBefore, nativeEvents, "Equal native assignments must remain silent.");
        Assert.IsGreaterThan(0, portableEvents);
        Assert.IsGreaterThan(0, nativeEvents);
        Assert.AreSame<object>(pair.Portable, pair.Platform.PortableContext);
        Assert.AreSame(pair.Portable.XOP, pair.Mappable.XOP);

        void localCapture(string step) => states.Add(
            $"{step}: Count={pair.Values.Count}/{pair.NativeValues.Count}; " +
            $"ARGB={unchecked((uint)pair.Values.BackgroundColor):X8}/" +
            $"{unchecked((uint)pair.NativeValues.BackgroundColor):X8}");
    }

    [TestMethod]
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public void DependentColorCompletesInsideCountHandlerWithIndependentAuthority(bool button, bool portableFirst)
    {
        var pair = CreatePair(button, true);
        var authorities = pair.Portable.PortableContext.PCIAuthorities;
        int handlerCalls = 0;
        bool active = false;
        bool colorInside = false;
        pair.Native.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(INemesisPciValues.BackgroundColor))
            {
                colorInside = active;
                Assert.IsFalse(authorities[nameof(INemesisPciValues.BackgroundColor)].IsZero());
            }
            else if (e.PropertyName == nameof(INemesisPciValues.Count))
            {
                Assert.AreEqual(1, ++handlerCalls, "Count must not reenter its native subscriber.");
                Assert.IsFalse(authorities[nameof(INemesisPciValues.Count)].IsZero());
                active = true;
                try
                {
                    if (portableFirst)
                        pair.NativeValues.BackgroundColor = unchecked((int)0xFF336699);
                    else
                        pair.Values.BackgroundColor = unchecked((int)0xFF336699);
                }
                finally { active = false; }
            }
        };
        if (portableFirst) pair.Values.Count = 7;
        else pair.Native.SetValue(pair.CountProperty, 7);

        Assert.AreEqual(7, pair.Values.Count);
        Assert.AreEqual(7, pair.NativeValues.Count);
        Assert.AreEqual((nint)unchecked((int)0xFF336699), pair.Values.BackgroundColor);
        Assert.AreEqual(pair.Values.BackgroundColor, pair.NativeValues.BackgroundColor);
        Assert.AreEqual(1, handlerCalls);
        Assert.IsTrue(colorInside);
        Assert.AreNotSame(authorities[nameof(INemesisPciValues.Count)],
            authorities[nameof(INemesisPciValues.BackgroundColor)]);
        Assert.IsTrue(authorities[nameof(INemesisPciValues.Count)].IsZero());
        Assert.IsTrue(authorities[nameof(INemesisPciValues.BackgroundColor)].IsZero());
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ForeignPeerRejectionLeavesBothPairsIntact(bool button)
    {
        var first = CreatePair(button, true);
        var second = CreatePair(button, true);
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            first.Platform.PortableContext = second.Portable.PortableContext);
        Assert.ThrowsExactly<EUDContractException>(() =>
            second.Portable.PortableContext.PlatformContext = first.Platform);
        Assert.AreSame<object>(first.Portable, first.Platform.PortableContext);
        Assert.AreSame<object>(second.Portable, second.Platform.PortableContext);
        Assert.AreSame(first.Platform, first.Portable.PlatformContext);
        Assert.AreSame(second.Platform, second.Portable.PlatformContext);
    }

    private static bool IsValue(string? name) =>
        name is nameof(INemesisPciValues.Count) or nameof(INemesisPciValues.BackgroundColor);

    private static Pair CreatePair(bool button, bool portableFirst)
    {
        if (button)
        {
            if (portableFirst)
            {
                var portable = new OPNemesisPciButtonImpl();
                Assert.IsInstanceOfType<OPNemesisPciButton>(portable.PlatformContext);
                return new Pair(portable, (OPNemesisPciButton)portable.PlatformContext!,
                    OPNemesisPciButton.CountProperty);
            }
            var platform = new OPNemesisPciButton();
            return new Pair(platform.PortableContext, platform, OPNemesisPciButton.CountProperty);
        }
        else
        {
            if (portableFirst)
            {
                var portable = new OPNemesisPciViewImpl();
                Assert.IsInstanceOfType<OPNemesisPciView>(portable.PlatformContext);
                return new Pair(portable, (OPNemesisPciView)portable.PlatformContext!,
                    OPNemesisPciView.CountProperty);
            }
            var platform = new OPNemesisPciView();
            return new Pair(platform.PortableContext, platform, OPNemesisPciView.CountProperty);
        }
    }

    private sealed class Pair(IOnePageMappable portable, BindableObject native, BindableProperty countProperty)
    {
        public IOnePageMappable Portable { get; } = portable;
        public BindableObject Native { get; } = native;
        public IOnePagePlatformContext Platform => (IOnePagePlatformContext)Native;
        public IOnePageMappable Mappable => (IOnePageMappable)Native;
        public INemesisPciValues Values => (INemesisPciValues)Portable;
        public INemesisPciValues NativeValues => (INemesisPciValues)Native;
        public BindableProperty CountProperty { get; } = countProperty;
    }

    private enum ComponentId { View, Button }
}
