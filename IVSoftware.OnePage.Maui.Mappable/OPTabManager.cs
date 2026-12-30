using IVSoftware.OnePage.Portable.Interface.Framework;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui.Mappable;

public partial class OPTabManager : IOnePageTabManager
{
    /// <summary>
    /// Creates and selects a tab on the portable manager.
    /// </summary>
    public int CreateTab() => PortableContext.CreateTab();

    /// <summary>
    /// Reports the selected index, or -1 before the first creation.
    /// </summary>
    public int ActiveTab => PortableContext.ActiveTab;

    /// <summary>
    /// Requests selection without replacing the tab's retained state.
    /// </summary>
    public int ActivateTab(uint index) => PortableContext.ActivateTab(index);

    /// <summary>
    /// Shares the portable manager's live lookup scopes.
    /// </summary>
    public IReadOnlyDictionary<int, IOnePageDualKeyLookup> DKL => PortableContext.DKL;

    /// <summary>
    /// Shares the portable manager's retained tab nodes.
    /// </summary>
    public IReadOnlyDictionary<int, XElement> Tab => PortableContext.Tab;

    /// <summary>
    /// Reports the number of retained tabs.
    /// </summary>
    public int Count => PortableContext.Count;
}
