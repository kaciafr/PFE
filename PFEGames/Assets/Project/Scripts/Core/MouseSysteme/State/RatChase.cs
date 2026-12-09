using UnityEngine;

namespace Goblfin.State
{
    public class RatChase : IRatState
    {
        public float TargetSpeed => 3;
        private Transform target;

        public RatChase(Transform target)
        {
            this.target = target;
        }

        public void EnterState(RatBrain rat)
        {
            rat.bit.enabled = true;
        }

        public void Update(RatBrain rat)
        {
            rat.Agent.SetDestination(target.position);
        }

        public void Exit(RatBrain rat)
        {
            rat.bit.enabled = true;
        }
    }
}
