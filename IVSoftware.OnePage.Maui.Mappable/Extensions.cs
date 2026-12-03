using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Maui.Mappable
{
    public static partial class Extensions
    {
        public static BindableProperty CreatePortableBinding<TOwner, TValue>(
            this string propertyName,
            TValue defaultValue,
            Action<TOwner, TValue> apply)
            where TOwner : BindableObject
        {
            return BindableProperty.Create(
                propertyName,
                typeof(TValue),
                typeof(TOwner),
                defaultValue: defaultValue,
                propertyChanged: (bindable, _, value) =>
                    apply((TOwner)bindable, (TValue)value!));
        }
    }
}
