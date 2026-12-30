using IVSoftware.OnePage.Portable.Interface.Framework;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Deck;

namespace IVSoftware.OnePage.Maui.Mappable;

public partial class OPTabManager : IOnePageTabManager
{
    /// <summary>
    /// Reports the selected index, or -1 before the first creation.
    /// </summary>
    public int ActiveTab => PortableContext.ActiveTab;
    public IOnePageDeck? Deck => PortableContext.Deck;
    public IReadOnlyDictionary<Enum, IOnePageDeck> Decks => PortableContext.Decks;
    public IOnePageTabPresentation? Presentation => PortableContext.Presentation;

    /// <summary>
    /// Selects a tab or creates one when the index is outside the retained range.
    /// </summary>
    public int ActivateTab(uint index = 0) => PortableContext.ActivateTab(index);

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
