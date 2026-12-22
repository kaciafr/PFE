using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    [AutoStaticsCleanup]
    public static partial class OverlapCache<T> where T : class
    {
        private static Dictionary<GameObject, T> cache = new Dictionary<GameObject, T>();

        // ReSharper disable Unity.PerformanceAnalysis
        private static bool Register(GameObject gameObject, out T result)
        {
            result = gameObject.GetComponentInChildren<T>(false);

            var marker = gameObject.AddComponent<OverlapCacheMarker>();
            marker.Setup(Unregister);
            
            return cache.TryAdd(gameObject, result);
        }

        private static bool Unregister(GameObject gameObject)
        {
            return Unregister(gameObject, out _);
        }

        private static bool Unregister(GameObject gameObject, out T result)
        {
            return cache.Remove(gameObject, out result);
        }

        public static bool TryGet(GameObject gameObject, out T result)
        {
            if (!cache.TryGetValue(gameObject, out result))
                Register(gameObject, out result);

            return result != null;
        }
    }
}