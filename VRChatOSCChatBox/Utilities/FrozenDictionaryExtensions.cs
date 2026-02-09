using System.Collections.Frozen;

namespace VRChatOSCChatBox.Utilities;

public static class FrozenDictionaryExtensions
{
    extension<TKey, TValue>(FrozenDictionary<TKey, TValue> dict)
        where TKey : notnull
    {
        public TValue GetOr(TKey key, TValue @default)
        {
            return dict.TryGetValue(key, out var value) ? value : @default;
        }
    }

    extension<TKey, TValue>(FrozenDictionary<TKey, TValue> dict)
        where TKey : notnull
        where TValue : struct
    {
        public TValue? GetOrNullable(TKey key)
        {
            return dict.TryGetValue(key, out var value) ? value : null;
        }
    }

    extension<TKey, TValue>(FrozenDictionary<TKey, TValue> dict)
        where TKey : notnull
        where TValue : class
    {
        public TValue? GetOrNull(TKey key)
        {
            return dict.TryGetValue(key, out var value) ? value : null;
        }
    }
}
