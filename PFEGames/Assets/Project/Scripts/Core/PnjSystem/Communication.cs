using UnityEngine;

namespace Goblfin.PnjSystem
{
    public static class Communication
    {
        private static BrainPnj owner;

        public static bool IsFree => owner == null;

        public static bool TryTake(BrainPnj brain)
        {
            if (owner != null && owner != brain) return false;
            owner = brain;
            return true;
        }

        public static void EndAction(BrainPnj brain)
        {
            if (owner == brain) owner = null;      
        }

        public static bool SomeoneIsIn(BrainPnj brain) => !TryTake(brain);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => owner = null;
    }
}