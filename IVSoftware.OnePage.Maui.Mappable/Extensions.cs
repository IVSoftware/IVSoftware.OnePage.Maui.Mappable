using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Reflection;

namespace IVSoftware.OnePage.Maui.Mappable
{
    public enum HandleMauiNativePropertyResult
    {
        Offline,
        TwoWay,
    }
    public static partial class Extensions
    {
        /// <summary>
        /// Routes a native MAUI notification through the portable peer's shared authority.
        /// </summary>
        /// <remarks>
        /// The control owns its pending notifications and replays them after peer attachment.
        /// </remarks>
        public static HandleMauiNativePropertyResult HandleMauiNativePropertyChange(
            this BindableObject @this,
            string? propertyName,
            Action<string?> publishNative,
            PropertyChangedEventHandler publishPlatform)
        {
            propertyName ??= string.Empty;
            var auth =
                ((@this as IOnePagePlatformContext)
                ?.PortableContext   // MAUI Component bootstrap initializations before Portable context exists.
                ?.PCIAuthorities)
                ?[propertyName];
            if (auth is null)
            {
                publishNative(propertyName);
                return  HandleMauiNativePropertyResult.Offline;
            }
            else
            {
                var provenance = @this.IsTwoWayBindingSlotAhead(propertyName)
                    ? Provenance.Bindable
                    : Provenance.Native;
                using (auth.RequestAuthority(provenance))
                {
                    switch (auth.Authority)
                    {
                        case Provenance.Bindable:
                            if (!@this.UpdateTwoWayBinding(auth.Authority, propertyName))
                            {
                                publishNative(propertyName);
                            }
                            break;
                        case Provenance.Native:
                            if (!auth.HasRequestedAuthority(Provenance.Platform) &&
                                !@this.UpdateTwoWayBinding(auth.Authority, propertyName))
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
                return HandleMauiNativePropertyResult.TwoWay;
            }
        }

        /// <summary>
        /// Detects a native notification whose two-way bindable slot has a new value.
        /// </summary>
        public static bool IsTwoWayBindingSlotAhead(this BindableObject @this, string? propertyName)
        {
            return FindBindingProperties(@this, propertyName) is { } binding &&
                !binding.Slot.IsReadOnly &&
                !Equals(binding.Clr.GetValue(@this), @this.GetValue(binding.Slot));
        }

        /// <summary>
        /// Copies the authoritative value through an explicit peer exchange or CLR/bindable reconciliation.
        /// </summary>
        /// <remarks>
        /// The caller holds the authority for the duration of the update.
        /// </remarks>
        /// <returns>True if a value was copied.</returns>
        public static bool UpdateTwoWayBinding(this BindableObject @this, Provenance auth, string? propertyName)
        {

            // The portable base owns peer discovery, direction, comparison, and setter delivery.
            if (@this is IOnePagePlatformContext { PortableContext: OPMappableImpl portable } platform &&
                portable.SynchronizePlatformProperty(platform, propertyName, auth,
                    name => FindBindingProperties(@this, name) is not null))
            {
                return true;
            }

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
