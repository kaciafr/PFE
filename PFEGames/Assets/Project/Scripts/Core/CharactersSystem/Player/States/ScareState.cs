using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin.Player.States
{
    public class ScareState: IPnjStates
    {

        public StatePriority Priority => StatePriority.KaijuPriority;
        public float AgentSpeed => GameMetrix.GuardChaseSpeed + 1;
        public ScareState(HumainBrain humainBrain)
        {
        }
        public void EnterState(HumainBrain humainBrain)
        {
            Debug.Log("Entering ScareState");
        }

        public void UpdateState(HumainBrain humainBrain)
        {
            if (humainBrain.Agent == null || !humainBrain.Agent.enabled || humainBrain.HouseTransform == null)
                return;

            humainBrain.Agent.SetDestination(humainBrain.HouseTransform.position);

            if (!humainBrain.Agent.pathPending && humainBrain.Agent.remainingDistance <= humainBrain.Agent.stoppingDistance + 0.25f)
            {
                humainBrain.gameObject.SetActive(false);
            }
        }

        public void ExitState(HumainBrain humainBrain)
        {
            
        }
    }
}