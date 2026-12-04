using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.PCI;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Reflection;

namespace IVSoftware.OnePage.Maui.Mappable
{
    public static partial class Extensions
    {
        /// <summary>
        /// Routes a native MAUI notification through the portable peer's shared authority.
        /// </summary>
        /// <remarks>
        /// The control owns its pending notifications and replays them after peer attachment.
        /// </remarks>
        public static void HandleMauiNativePropertyChange(
            this BindableObject @this,
            string? propertyName,
            ref PCIOfflineQueue? nativeQueue,
            Action<string?> publishNative,
            PropertyChangedEventHandler publishPlatform)
        {
            var authorities = (@this as IOnePagePortableContext)?.PCIAuthorities;
            if (authorities is null)
            {
                (nativeQueue ??= new PCIOfflineQueue()).Enqueue(propertyName);
                publishNative(propertyName);
                return;
            }

            propertyName ??= string.Empty;
            var auth = authorities[propertyName];
            var provenance = @this.IsTwoWayBindingSlotAhead(propertyName)
                ? Provenance.Bindable
                : Provenance.Native;
            using (auth.RequestAuthority(provenance))
            {
                switch (auth.Authority)
                {
                    case Provenance.Bindable:
                        @this.UpdateTwoWayBinding(auth.Authority, propertyName);
                        break;
                    case Provenance.Native:
                        if (!auth.HasRequestedAuthority(Provenance.Platform))
                        {
                            publishPlatform(@this, new PropertyChangedEventArgs(propertyName));
                        }
                        break;
                    case Provenance.Portable:
                    case Provenance.Platform:
                        break;
                    default:
                        @this.ThrowHard<NotSupportedException>($"The {auth.Authority.ToFullKey()} case is not supported.");
                        break;
                }
            }
        }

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
