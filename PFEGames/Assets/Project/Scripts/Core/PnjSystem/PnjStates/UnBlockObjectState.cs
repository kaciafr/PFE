using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class UnBlockObjectState : IPnjStates
    {
        public StatePriority Priority => StatePriority.UnBlockProblem;
        private DoorInteract objectblock;
        public float AgentSpeed => 0;
        public UnBlockObjectState(DoorInteract objectblock)
        {
            this.objectblock = objectblock;
        }
        
        public void EnterState(HumainBrain humainBrain)
        {
            Communication.SomeoneIsIn(humainBrain);
            humainBrain.transform.LookAt(objectblock.transform);
        }
        
        public void UpdateState(HumainBrain humainBrain)
        { 
            humainBrain.Animator.SetTrigger("Kicking");
            if(objectblock.DoorState is DoorBlockedState)
                objectblock.Interact();
            else
            {
                humainBrain.PnjGoTo(new PatrolState(humainBrain));
            }
        }

        public void ExitState(HumainBrain humainBrain)
        {
            Communication.EndAction(humainBrain);
        }
    }
}