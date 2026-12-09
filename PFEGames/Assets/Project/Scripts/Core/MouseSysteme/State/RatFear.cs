using UnityEngine;

namespace Goblfin
{
    public class RatFear : IRatState
    {
        private Transform fireFear;
        public float TargetSpeed => -1;
        public RatFear(Transform fearTarget)
        {
            fireFear =  fearTarget;
        }

        public void EnterState(RatBrain rat)
        {
        }

        public void Update(RatBrain rat)
        {
            
        }

        public void Exit(RatBrain rat)
        {
        }
    }
}
