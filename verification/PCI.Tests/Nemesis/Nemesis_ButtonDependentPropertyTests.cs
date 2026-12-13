using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using IVSoftware.OnePage.Portable.Events;
using Microsoft.Maui.Graphics;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

/// <summary>
/// Verifies a synchronous Count handler's dependent color change in both PCI directions.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; Button peer verification alongside the unchanged ContentView tests.
/// - The handler changes color through the opposite endpoint before Count dispatch returns.
/// - Counts include every native and PCI notification for both properties, including projected echoes.
/// </remarks>
[TestClass]
public sealed class Nemesis_ButtonDependentPropertyTests
{
    /// <summary>
    /// Each property publishes once per surface while its own authority epoch overlaps Count's epoch.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void CountHandlerChangesBackgroundColorOnceInBothDirections(bool portableFirst)
    {
        var impl = Nemesis_OnePageTestPCIButton.CreatePortablePair();
        Assert.IsInstanceOfType<Nemesis_OnePageTestPCIButton>(impl.PlatformContext);
        var platform = (Nemesis_OnePageTestPCIButton)impl.PlatformContext;
        var xop = impl.XOP;
        var appModel = new object();
        platform.BindingContext = appModel;
        const int nextCount = 7;
        const int nextArgb = unchecked((int)0xFF336699);
        const string countName = nameof(IOnePageTestPCI.Count);
        const string colorName = nameof(IOnePageTestPCI.BackgroundColor);
        var nativeEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var platformEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var portableEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var handlerCalls = 0;
        var handlerActive = false;
        var colorObservedInsideHandler = false;

        ((Button)platform).PropertyChanged += (sender, e) => localRecord(nativeEvents, sender, e);
        impl.PropertyChanged += (sender, e) => localRecord(portableEvents, sender, e);
        platform.PropertyChanged += (sender, e) =>
        {
            localRecord(platformEvents, sender, e);
            if (e.PropertyName == colorName)
            {
                colorObservedInsideHandler = handlerActive;
            }
            else if (e.PropertyName == countName)
            {
                handlerCalls++;
                Assert.AreEqual(1, handlerCalls, "A repeated Count callback is an echo.");
                handlerActive = true;
                try
                {
                    if (portableFirst)
                    {
                        // New Count authority is active: native color must get its own Native epoch.
                        platform.BackgroundColor = Color.FromInt(nextArgb);
                    }
                    else
                    {
                        // Native Count authority is active: portable color must get its own New epoch.
                        impl.BackgroundColor = nextArgb;
                    }
                }
                finally
                {
                    handlerActive = false;
                }
            }
        };

        if (portableFirst)
        {
            impl.Count = nextCount;
        }
        else
        {
            platform.Count = nextCount;
        }

        Assert.AreEqual(nextCount, impl.Count);
        Assert.AreEqual(nextCount, platform.Count);
        Assert.AreEqual((nint)nextArgb, impl.BackgroundColor);
        Assert.AreEqual(nextArgb, platform.BackgroundColor.ToInt());
        Assert.AreEqual(1, handlerCalls);
        Assert.IsTrue(colorObservedInsideHandler,
            "Dependent color PCI must publish while the Count handler is still active.");

        string actual = localSnapshot();
        const string expected = """
            native:Count=1; BackgroundColor=1
            platform PCI:Count=1; BackgroundColor=1
            portable PCI:Count=1; BackgroundColor=1
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual,
            $"Initiating Count endpoint: {(portableFirst ? "portable" : "native")}. " +
            $"Every physical and logical notification is counted; echoes are not filtered.\nObserved:\n{actual}");

        foreach (string propertyName in new[] { countName, colorName })
        {
            var native = nativeEvents.Single(e => e.Args.PropertyName == propertyName);
            var pci = platformEvents.Single(e => e.Args.PropertyName == propertyName);
            var portable = portableEvents.Single(e => e.Args.PropertyName == propertyName);
            bool portableOrigin = propertyName == countName ? portableFirst : !portableFirst;

            Assert.AreSame(platform, native.Sender);
            Assert.AreEqual(typeof(PropertyChangedEventArgs), native.Args.GetType());
            Assert.AreEqual(portableOrigin ? typeof(PortablePropertyChangedEventArgs) :
                typeof(PlatformPropertyChangedEventArgs), pci.Args.GetType());
            Assert.AreSame(portableOrigin ? (object)impl : platform, pci.Sender);
            Assert.AreSame(pci.Sender, portable.Sender);
            Assert.AreSame(pci.Args, portable.Args);
        }

        // Equal values must not begin another journey through either endpoint.
        impl.Count = nextCount;
        platform.Count = nextCount;
        impl.BackgroundColor = nextArgb;
        platform.BackgroundColor = Color.FromInt(nextArgb);
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), localSnapshot());
        Assert.AreEqual(1, handlerCalls);
        Assert.AreSame(impl, platform.PortableContext);
        Assert.AreSame(platform, impl.PlatformContext);
        Assert.AreSame(xop, platform.XOP);
        Assert.AreSame(appModel, platform.BindingContext);

        void localRecord(List<(object? Sender, PropertyChangedEventArgs Args)> events,
            object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is countName or colorName)
            {
                events.Add((sender, e));
            }
        }

        string localSnapshot() => string.Join("\n",
            localCounts("native", nativeEvents),
            localCounts("platform PCI", platformEvents),
            localCounts("portable PCI", portableEvents));

        string localCounts(string surface, List<(object? Sender, PropertyChangedEventArgs Args)> events) =>
            $"{surface}:Count={events.Count(e => e.Args.PropertyName == countName)}; " +
            $"BackgroundColor={events.Count(e => e.Args.PropertyName == colorName)}";
    }
}
