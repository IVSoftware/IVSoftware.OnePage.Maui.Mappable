using IVSoftware.OnePage.Portable.PCI;
using System.Reflection;

namespace IVSoftware.OnePage.Maui.Mappable
{
    public static partial class Extensions
    {
        /// <summary>
        /// Detects a native notification whose two-way bindable slot has a new value.
        /// </summary>
        public static bool IsTwoWayBindingSlotAhead(this BindableObject @this, string? propertyName)
        {
            return FindBindingProperties(@this, propertyName) is { } binding &&
                binding.Slot.DefaultBindingMode == BindingMode.TwoWay &&
                !binding.Slot.IsReadOnly &&
                !Equals(binding.Clr.GetValue(@this), @this.GetValue(binding.Slot));
        }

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
                FindBindingProperties(@this, propertyName) is not { } binding)
            {
                return false;
            }

            var clrValue = binding.Clr.GetValue(@this);
            var slotValue = @this.GetValue(binding.Slot);
            if (Equals(clrValue, slotValue))
            {
                return false;
            }

            if (auth == Provenance.Bindable)
            {
                binding.Clr.SetValue(@this, slotValue);
            }
            else
            {
                @this.SetValue(binding.Slot, clrValue);
            }

            return true;
        }

        private static (PropertyInfo Clr, BindableProperty Slot)? FindBindingProperties(
            BindableObject target, string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                return null;
            }

            var type = target.GetType();
            if (type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance)
                    is not { GetMethod: { IsPublic: true }, SetMethod: { IsPublic: true } } clrProperty ||
                type.GetField(
                    $"{propertyName}Property",
                    BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                    ?.GetValue(null) is not BindableProperty bindableProperty ||
                bindableProperty.PropertyName != propertyName)
            {
                return null;
            }

            return (clrProperty, bindableProperty);
        }
    }
}
