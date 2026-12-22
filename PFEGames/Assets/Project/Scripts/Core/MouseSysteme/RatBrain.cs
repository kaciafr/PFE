using System.Collections.Generic;
using Goblfin.PnjSystem;
using Goblfin.PnjSystem.Runtime;
using Goblfin.State;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin
{
    public class RatBrain : MonoBehaviour
    {
        [field:SerializeField] public NavMeshAgent Agent {get; private set;}
        [field:SerializeField] public List<PointTime> RoutinePattern {get; private set;} = new List<PointTime>();
        [field: SerializeField] public KillZone bit;
        public IRatState PnjStates { get; private set; }
        private float targetSpeed;

        private void Start()
        {
            Agent = GetComponent<NavMeshAgent>();
            bit = GetComponent<KillZone>();
            bit.enabled = false;
            RatGoTo(new RatPatrol());
        }

        private void Update()
        {
            PnjStates?.Update(this);
            UpdateSpeed();
        }
        public void RatGoTo(IRatState state)
        {
            if (!Agent.enabled) return;
            PnjStates?.Exit(this);
            PnjStates = state;
            targetSpeed = state.TargetSpeed;
            PnjStates?.EnterState(this);
        }
        
        private void UpdateSpeed()
        {
            if (!Agent.enabled) return;

            float rate = targetSpeed > Agent.speed ? 3 : 8;
            Agent.speed = Mathf.MoveTowards(Agent.speed, targetSpeed, rate * Time.deltaTime);
        }
    }
}
