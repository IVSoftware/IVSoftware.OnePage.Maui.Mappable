using IVSoftware.OnePage.Portable.PCI;
using System.Reflection;

namespace IVSoftware.OnePage.Maui.Mappable
{
    public static partial class Extensions
    {
        /// <summary>
        /// Copies the authoritative value between a bindable slot and its matching CLR property.
        /// </summary>
        /// <remarks>
        /// The caller holds the authority for the duration of the update.
        /// </remarks>
        /// <returns>True if a value was copied.</returns>
        public static bool UpdateTwoWayBinding(this BindableObject @this, Provenance auth, string? propertyName)
        {
            if (auth is not (Provenance.Bindable or Provenance.Portable) ||
                string.IsNullOrEmpty(propertyName))
            {
                return false;
            }

            var type = @this.GetType();
            if (type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance)
                    is not { GetMethod: { IsPublic: true }, SetMethod: { IsPublic: true } } clrProperty ||
                type.GetField(
                    $"{propertyName}Property",
                    BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                    ?.GetValue(null) is not BindableProperty bindableProperty ||
                bindableProperty.PropertyName != propertyName)
            {
                return false;
            }

            var clrValue = clrProperty.GetValue(@this);
            var slotValue = @this.GetValue(bindableProperty);
            if (Equals(clrValue, slotValue))
            {
                return false;
            }

            if (auth == Provenance.Bindable)
            {
                clrProperty.SetValue(@this, slotValue);
            }
            else
            {
                @this.SetValue(bindableProperty, clrValue);
            }

            return true;
        }
    }
}
