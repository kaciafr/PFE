using Goblfin.PnjSystem.Logic;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
	public class IntrigueState : IPnjStates
	{
		public StatePriority Priority => StatePriority.Intrigue;
		public float AgentSpeed {get; set;}
		private Vector3 targetPosition;
		private ISondDetected sondTarget;
		private IDetected cachedDetected;
		private VisionCone vision;

		public IntrigueState(ISondDetected sondTarget,Transform dangerTarget)
		{
			this.sondTarget = sondTarget;
			targetPosition = sondTarget.Transform.position;
			if (dangerTarget != null)
				cachedDetected = dangerTarget.GetComponentInParent<IDetected>();
		}

		public void EnterState(BrainPnj brainPnj)
		{
			AgentSpeed = brainPnj.Data.GuardPatrolSpeed;
			vision = brainPnj.Vision;
			brainPnj.Move.SetAutoRotation(false);
			brainPnj.Move.MoveTo(targetPosition);
		}

		public void UpdateState(BrainPnj brainPnj)
		{
			if (vision != null && cachedDetected is Component seen && seen && vision.CanSee(cachedDetected))
			{
				brainPnj.PnjGoTo(new ChaseState(cachedDetected));
				return; 
			}
			
			if (sondTarget is Component source && source && sondTarget.Transform != null)
			{
				targetPosition = sondTarget.Transform.position;
				brainPnj.Move.Track(targetPosition);
			}
			
			brainPnj.Move.Face(targetPosition);
			if (brainPnj.Move.PathFailed || brainPnj.Move.Arrived(0.2f))
				brainPnj.PnjGoTo(new SearchState(brainPnj,targetPosition));

			
		}

		public void ExitState(BrainPnj brainPnj)
		{
			brainPnj.Move.SetAutoRotation(true);
		}
	}
}