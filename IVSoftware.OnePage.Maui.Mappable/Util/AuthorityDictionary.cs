using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Disposable;

namespace IVSoftware.OnePage.Maui.Mappable.Util
{
    public class AuthorityDictionary<T>
        : Dictionary<string, AuthorityEpochProvider<T>>
        where T: struct, Enum
    {
        public new AuthorityEpochProvider<T> this[string key]
        {
            get
            {
                if (!TryGetValue(key, out var authority))
                {
                    authority = new AuthorityEpochProvider<T>();
                    base[key] = authority;
                }
                return authority;
            }
            set
            {
                base[key] = value;
            }
        }
    }
}
