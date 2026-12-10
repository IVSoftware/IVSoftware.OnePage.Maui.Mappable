using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

/// <summary>
/// Supplies a concrete test peer over the abstract production mappable implementation.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only construction bridge for the unchanged PCI checks.
/// - The project alias retains existing test source; all state and notification behavior remain inherited.
/// </remarks>
public class Nemesis_TestMappableImpl : IVSoftware.OnePage.Portable.OPMappableImpl
{
    /// <summary>
    /// Exercises portable-first discovery through the production constructor.
    /// </summary>
    public Nemesis_TestMappableImpl() { }

    /// <summary>
    /// Retains the existing platform endpoint through the production constructor.
    /// </summary>
    public Nemesis_TestMappableImpl(IOnePagePlatformContext? platform) : base(platform) { }
}
