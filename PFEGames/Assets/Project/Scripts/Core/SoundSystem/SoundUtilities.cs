using System;
using System.Collections.Generic;
using UnityEngine;

namespace Goblfin.SoundSystem
{
    public static class SoundUtilities
    {

        public static Dictionary<TKey, TValue> InitializeDictionary<TKey, TValue>(
            IEnumerable<TValue> items,
            Func<TValue, TKey> keySelector)
        {
            var dictionary = new Dictionary<TKey, TValue>();

            if (items == null) return dictionary;
            foreach (TValue item in items)
            {
                if (item is null) continue;
                TKey key = keySelector(item);

                if (!dictionary.TryAdd(key, item))
                    Debug.LogWarning($"{typeof(TKey).Name} en double : {key}");
            }

            return dictionary;
        }
    }
}