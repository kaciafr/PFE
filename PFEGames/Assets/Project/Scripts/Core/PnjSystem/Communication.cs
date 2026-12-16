using UnityEngine;

namespace Goblfin.PnjSystem
{
    public static class Communication
    {
        private static HumainBrain owner;

        public static bool IsFree => owner == null;

        public static bool TryTake(HumainBrain humainBrain)
        {
            if (owner != null && owner != humainBrain) return false;
            owner = humainBrain;
            return true;
        }

        public static void EndAction(HumainBrain humainBrain)
        {
            if (owner == humainBrain) owner = null;      
        }

        public static bool SomeoneIsIn(HumainBrain humainBrain) => !TryTake(humainBrain);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => owner = null;
    }
}