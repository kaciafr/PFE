using UnityEngine;

namespace Goblfin.PnjSystem
{
    public static class Communication
    {
        private static BrainPnj owner;

        public static bool IsFree => owner == null;

        public static bool TryTake(BrainPnj humainBrain)
        {
            if (owner != null && owner != humainBrain) return false;
            owner = humainBrain;
            return true;
        }

        public static void EndAction(BrainPnj humainBrain)
        {
            if (owner == humainBrain) owner = null;      
        }

        public static bool SomeoneIsIn(BrainPnj humainBrain) => !TryTake(humainBrain);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => owner = null;
    }
}