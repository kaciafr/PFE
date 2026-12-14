using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin.Player.States
{
    public class ScareState: IPnjStates
    {

        public StatePriority Priority => StatePriority.KaijuPriority;
        public float AgentSpeed => GameMetrix.GuardChaseSpeed + 1;
        public ScareState(BrainPnj brainPnj)
        {
        }
        public void EnterState(BrainPnj brainPnj)
        {
            Debug.Log("Entering ScareState");
        }

        public void UpdateState(BrainPnj brainPnj)
        {
            if (brainPnj.Agent == null || !brainPnj.Agent.enabled || brainPnj.HouseTransform == null)
                return;

            brainPnj.Agent.SetDestination(brainPnj.HouseTransform.position);

            if (!brainPnj.Agent.pathPending && brainPnj.Agent.remainingDistance <= brainPnj.Agent.stoppingDistance + 0.25f)
            {
                brainPnj.gameObject.SetActive(false);
            }
        }

        public void ExitState(BrainPnj brainPnj)
        {
            
        }
    }
}