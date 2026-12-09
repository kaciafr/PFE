using Goblfin.PnjSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin
{
    public class RatPatrol : IRatState
    {
        public float TargetSpeed => 1;
        private bool isWaiting;
        private PointTime currentPoint;
        private RatBrain ratt;
        private float waitTimer;
        private int currentStep;
        public void EnterState(RatBrain rat)
        {
            ratt = rat;
            isWaiting = false;
        }

        public void Update(RatBrain rat)
        {
            if (rat.RoutinePattern.Count == 0) return;
            if (!isWaiting)
            {
                if (!rat.Agent.pathPending && rat.Agent.remainingDistance <= rat.Agent.stoppingDistance + 0.1f)
                {
                    isWaiting = true;
                }
                return;
            }
            waitTimer -= Time.deltaTime;
            
            if (waitTimer > 0f) return;
            LeavePoint();
        }

        public void Exit(RatBrain rat)
        {
            isWaiting = false;
        }
        
        private void LeavePoint()
        {
            isWaiting = false;
            currentStep = (currentStep + 1) % ratt.RoutinePattern.Count;
            GoToCurrentPoint();
        }

        private void GoToCurrentPoint()
        {
            if (ratt.RoutinePattern.Count == 0) return;
            ratt.Agent.destination = ratt.RoutinePattern[currentStep].transform.position;
        }
    }
}
