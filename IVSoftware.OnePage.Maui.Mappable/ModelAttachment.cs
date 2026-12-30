using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Mappable;

namespace IVSoftware.OnePage.Maui.Mappable;

/// <summary>
/// Supplies settled native containment for detached deck children.
/// </summary>
public static class ModelAttachment
{
    /// <summary>
    /// Attaches detached children on load; deck hosts own their admission during construction.
    /// </summary>
    public static void AttachWhenLoaded(VisualElement view)
    {
        view.Loaded += (_, _) =>
        {
            if (view is not IOnePageMappable mapped) return;
            if (mapped.PortableContext is not IOnePageMappable component) return;
            // A cancelled host must remain detached when its native view loads.
            if (component is IVSoftware.OnePage.Portable.Interface.Deck.IOnePageTabPresentation) return;
            if (component.XOP.Parent is not null) return;

            for (var parent = view.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is not IOnePageMappable owner) continue;
                component.PXOP = owner.XOP;
                return;
            }
            component.PXOP = Framework.Model;
        };
    }
}
