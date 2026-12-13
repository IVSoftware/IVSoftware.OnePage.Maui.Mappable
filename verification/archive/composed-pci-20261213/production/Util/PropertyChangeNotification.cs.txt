using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IVSoftware.OnePage.Maui.Mappable.Util
{
    /// <summary>
    /// Retains the initiating payload and publication state for one synchronous property epoch.
    /// </summary>
    public sealed class PropertyChangeNotification
    {
        /// <summary>
        /// Captures the original sender and arguments before virtual projection runs.
        /// </summary>
        public PropertyChangeNotification(object? sender, PropertyChangedEventArgs args)
        {
            Sender = sender;
            Args = args;
        }

        /// <summary>
        /// Preserves the initiating event sender across native callbacks.
        /// </summary>
        public object? Sender { get; }

        /// <summary>
        /// Preserves marked arguments and receives a platform claim for raw arguments before publication.
        /// </summary>
        public PropertyChangedEventArgs Args { get; internal set; }

        /// <summary>
        /// Records native delivery or admission before invoking synchronous native subscribers.
        /// </summary>
        public bool NativePublished { get; set; }

        /// <summary>
        /// Prevents reentrant PCI publication during the same property epoch.
        /// </summary>
        public bool PciPublished { get; set; }
    }
}
