using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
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

            // Inherited properties exchange with the peer, not with their own native slot.
            if (auth is Provenance.Native or Provenance.Bindable or Provenance.Portable &&
                FindTypeExchangeProperties(@this, propertyName) is { } exchange)
            {
                var fromPlatform = auth != Provenance.Portable;
                var source = fromPlatform ? exchange.Platform : exchange.Portable;
                var destination = fromPlatform ? exchange.Portable : exchange.Platform;
                object sourceOwner = fromPlatform ? @this : exchange.Peer;
                object destinationOwner = fromPlatform ? exchange.Peer : @this;
                var value = source.GetValue(sourceOwner);
                if (Equals(value, destination.GetValue(destinationOwner)))
                {
                    return false;
                }

                // The receiving setter publishes under the existing shared authority epoch.
                destination.SetValue(destinationOwner, value);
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

        /// <summary>
        /// Resolves explicitly listed, same-name properties on the two peers.
        /// </summary>
        private static (PropertyInfo Platform, PropertyInfo Portable, IOnePagePortableContext Peer)? FindTypeExchangeProperties(
            BindableObject target, string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName) ||
                target is not IOnePageTypeExchangeAbstraction ||
                target is not IOnePagePlatformContext { PortableContext: { } peer })
            {
                return null;
            }

            foreach (var contract in target.GetType().GetInterfaces())
            {
                if (!typeof(IOnePageTypeExchangeAbstraction).IsAssignableFrom(contract))
                {
                    continue;
                }

                foreach (var property in contract.GetProperties())
                {
                    if (property.Name != propertyName ||
                        property.GetCustomAttribute<OnePageTypeExchangeAbstractionAttribute>() is not { } declaration ||
                        property is not { CanRead: true, CanWrite: true } ||
                        // Renamed properties need notification-name translation as a separate increment.
                        (declaration.Portable is { } portableName && portableName != propertyName) ||
                        (declaration.HasNativeBinding && FindBindingProperties(target, propertyName) is null) ||
                        peer.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance)
                            is not { GetMethod.IsPublic: true, SetMethod.IsPublic: true } portableProperty ||
                        property.PropertyType != portableProperty.PropertyType)
                    {
                        continue;
                    }

                    return (property, portableProperty, peer);
                }
            }

            return null;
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
