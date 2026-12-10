using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using IVSoftware.OnePage.Maui;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using Microsoft.Maui.Graphics;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

/// <summary>
/// Verifies two-way count and color values together with exact PCI notification identity.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; Button peer verification alongside the unchanged ContentView tests.
/// - Real handler-free MAUI properties prove managed adaptation, not Android/iOS native presentation.
/// </remarks>
[TestClass]
public sealed class Nemesis_ButtonTwoWayPropertyTests
{
    /// <summary>
    /// Portable contract writes and native writes converge once while same-value assignments stay silent.
    /// </summary>
    [TestMethod]
    public void CountAndBackgroundColorRoundTripThroughThePortableContract()
    {
        var impl = Nemesis_OnePageTestPCIButton.CreatePortablePair();
        Assert.IsInstanceOfType<Nemesis_OnePageTestPCIButton>(impl.PlatformContext);
        var native = (Nemesis_OnePageTestPCIButton)impl.PlatformContext;
        IOnePageTestPCI portable = impl;
        IOnePageTestPCI platformContract = native;
        var appModel = new object();
        native.BindingContext = appModel;
        var xop = impl.XOP;
        var states = new List<string>();
        var trace = new List<string>();
        var platformEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var portableEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var nativeEvents = new List<string>();
        native.PropertyChanged += (sender, e) =>
        {
            if (e.PropertyName is nameof(IOnePageTestPCI.Count) or nameof(IOnePageTestPCI.BackgroundColor))
            {
                platformEvents.Add((sender, e));
                trace.Add($"platform:{e.GetType().Name}:{e.PropertyName}");
            }
        };
        impl.PropertyChanged += (sender, e) =>
        {
            if (e.PropertyName is nameof(IOnePageTestPCI.Count) or nameof(IOnePageTestPCI.BackgroundColor))
            {
                portableEvents.Add((sender, e));
                trace.Add($"portable:{e.GetType().Name}:{e.PropertyName}");
            }
        };
        ((Button)native).PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(IOnePageTestPCI.Count) or nameof(IOnePageTestPCI.BackgroundColor))
            {
                nativeEvents.Add(e.PropertyName);
            }
        };

        // Reaffirming either lateral must not duplicate the Button's portable subscription.
        ((IOnePagePortableContext)impl).PlatformContext = native;
        ((IOnePagePlatformContext)native).PortableContext = impl;

        localCapture("initial");
        portable.Count = 7;
        portable.BackgroundColor = unchecked((int)0xFF336699);
        localCapture("portable");
        Assert.AreEqual(0x33 / 255f, native.BackgroundColor.Red, 0.00001f);
        Assert.AreEqual(0x66 / 255f, native.BackgroundColor.Green, 0.00001f);
        Assert.AreEqual(0x99 / 255f, native.BackgroundColor.Blue, 0.00001f);
        Assert.AreEqual(1f, native.BackgroundColor.Alpha, 0.00001f);

        native.Count = 11;
        native.BackgroundColor = new Color(0x44 / 255f, 0x88 / 255f, 0xCC / 255f, 0x80 / 255f);
        localCapture("native");
        Assert.AreEqual((nint)unchecked((int)0x804488CC), portable.BackgroundColor);

        platformContract.BackgroundColor = unchecked((int)0xFF112233);
        localCapture("platform-contract");
        Assert.AreEqual(0x11 / 255f, native.BackgroundColor.Red, 0.00001f);
        Assert.AreEqual(0x22 / 255f, native.BackgroundColor.Green, 0.00001f);
        Assert.AreEqual(0x33 / 255f, native.BackgroundColor.Blue, 0.00001f);

        // Independent values are already aligned. Repeating through either endpoint must stay silent.
        portable.Count = 11;
        native.Count = 11;
        portable.BackgroundColor = unchecked((int)0xFF112233);
        platformContract.BackgroundColor = unchecked((int)0xFF112233);
        localCapture("same-values");

        string actual = string.Join("\n", states);
        string expected = """
            initial: Count=0/0; ARGB=00000000/00000000
            portable: Count=7/7; ARGB=FF336699/FF336699
            native: Count=11/11; ARGB=804488CC/804488CC
            platform-contract: Count=11/11; ARGB=FF112233/FF112233
            same-values: Count=11/11; ARGB=FF112233/FF112233
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);

        actual = string.Join("\n", trace);
        expected = """
            platform:PortablePropertyChangedEventArgs:Count
            portable:PortablePropertyChangedEventArgs:Count
            platform:PortablePropertyChangedEventArgs:BackgroundColor
            portable:PortablePropertyChangedEventArgs:BackgroundColor
            portable:PlatformPropertyChangedEventArgs:Count
            platform:PlatformPropertyChangedEventArgs:Count
            portable:PlatformPropertyChangedEventArgs:BackgroundColor
            platform:PlatformPropertyChangedEventArgs:BackgroundColor
            portable:PlatformPropertyChangedEventArgs:BackgroundColor
            platform:PlatformPropertyChangedEventArgs:BackgroundColor
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
        Assert.HasCount(5, portableEvents);
        Assert.HasCount(5, platformEvents);
        CollectionAssert.AreEqual(new[] { "Count", "BackgroundColor", "Count", "BackgroundColor", "BackgroundColor" }, nativeEvents);
        for (int index = 0; index < portableEvents.Count; index++)
        {
            Assert.AreSame(index < 2 ? impl : native, portableEvents[index].Sender);
            Assert.AreSame(portableEvents[index].Sender, platformEvents[index].Sender);
            Assert.AreSame(portableEvents[index].Args, platformEvents[index].Args);
        }
        Assert.AreSame(impl, native.PortableContext);
        Assert.AreSame(native, impl.PlatformContext);
        Assert.AreSame(xop, native.XOP);
        Assert.AreSame(xop, impl.XOP);
        Assert.AreSame(appModel, native.BindingContext);

        void localCapture(string checkpoint) => states.Add(
            $"{checkpoint}: Count={portable.Count}/{native.Count}; " +
            $"ARGB={unchecked((uint)portable.BackgroundColor):X8}/{unchecked((uint)platformContract.BackgroundColor):X8}");
    }

    /// <summary>
    /// Both Button construction entry points retain one owner and one canonical model node.
    /// </summary>
    [TestMethod]
    public void ButtonBilateralConstructionRetainsOneOwnerAndXop()
    {
        int previews = 0;
        Framework.PreviewType += localPreview;
        try
        {
            var platformFirst = new OPTMappableButton();
            Assert.AreEqual(0, previews, "An existing Button must bypass discovery.");
            var firstOwner = platformFirst.PortableContext;
            Assert.AreSame(platformFirst, firstOwner.PlatformContext);
            Assert.AreSame(firstOwner, firstOwner.PortableContext);
            Assert.AreSame(platformFirst.XOP, firstOwner.XOP);

            var portableFirst = new OPMappableImpl();
            Assert.AreEqual(1, previews);
            Assert.IsInstanceOfType<OPTMappableButton>(portableFirst.PlatformContext);
            var button = (OPTMappableButton)portableFirst.PlatformContext;
            Assert.AreSame(portableFirst, button.PortableContext);
            Assert.AreSame(button, button.PlatformContext);
            Assert.AreSame(portableFirst.XOP, button.XOP);
            Assert.AreNotSame(platformFirst.XOP, button.XOP);
        }
        finally
        {
            Framework.PreviewType -= localPreview;
        }

        void localPreview(object? sender, PreviewTypeEventArgs e)
        {
            previews++;
            e.BestUI = typeof(OPTMappableButton);
        }
    }

}
