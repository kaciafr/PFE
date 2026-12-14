using UnityEngine;

namespace Goblfin
{
    public class CheeseState : IRatState
    {
        private Transform cheeseTransform;
        public CheeseState(Transform cheeseTransform)
        {
            this.cheeseTransform = cheeseTransform;
        }

        public float TargetSpeed => 5;
        public void EnterState(RatBrain rat)
        {
            Debug.Log($"Cheese detected on table: {cheeseTransform.name}");
        }

        public void Update(RatBrain rat)
        {
            rat.Agent.SetDestination(cheeseTransform.position);
        }

        public void Exit(RatBrain rat)
        {
        }
    }
}
