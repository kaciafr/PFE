using Goblfin.PnjSystem;
using Goblfin.PnjSystem.Logic;
using UnityEngine;

namespace Goblfin.Player.States
{
    public class ScareState: IPnjStates
    {

        public StatePriority Priority => StatePriority.KaijuPriority;
        public float AgentSpeed { get; set;}
        public void EnterState(BrainPnj brainPnj)
        {
            Debug.Log("Entering ScareState");
            AgentSpeed = brainPnj.Data.GuardChaseSpeed + 1;
            if (brainPnj.HouseTransform != null) brainPnj.Move.MoveTo(brainPnj.HouseTransform.position);
        }

        public void UpdateState(BrainPnj brainPnj)
        {
            if (!brainPnj.Move.Ready || brainPnj.HouseTransform == null)
                return;

            brainPnj.Move.Track(brainPnj.HouseTransform.position);

            if (brainPnj.Move.Arrived(0.25f))
            {
                brainPnj.gameObject.SetActive(false);
            }
        }

        public void ExitState(BrainPnj brainPnj)
        {
        }
    }
}