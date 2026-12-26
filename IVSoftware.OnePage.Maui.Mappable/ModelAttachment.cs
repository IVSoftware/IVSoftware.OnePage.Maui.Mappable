using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Mappable;

namespace IVSoftware.OnePage.Maui.Mappable;

/// <summary>
/// Supplies the settled native containment relationship to portable model admission.
/// </summary>
public static class ModelAttachment
{
    /// <summary>
    /// Requests attachment on load, after application composition can install its veto.
    /// </summary>
    public static void AttachWhenLoaded(VisualElement view)
    {
        view.Loaded += (_, _) =>
        {
            if (view is not IOnePageMappable mapped) return;
            if (mapped.PortableContext is not IOnePageMappable component) return;
            if (component.XOP.Parent is not null) return;

            for (var parent = view.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is not IOnePageMappable owner) continue;
                Framework.TryAttachToModel(component, owner.XOP);
                return;
            }
            Framework.TryAttachToModel(component, Framework.Model);
        };
    }
}
