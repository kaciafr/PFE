using UnityEngine;

namespace Goblfin.PnjSystem
{
	public class IntrigueState : IPnjStates
	{
		public StatePriority Priority => StatePriority.Intrigue;
		public float AgentSpeed => GameMetrix.GuardPatrolSpeed;
		private Vector3 targetPosition;
		private ISondDetected sondTarget;
		private Transform dangerTarget;
		private IDetected cachedDetected;
		private VisionCone vision;

		public IntrigueState(ISondDetected sondTarget,Transform dangerTarget)
		{
			this.sondTarget = sondTarget;
			this.dangerTarget = dangerTarget;
			targetPosition = sondTarget.Transform.position;
			if (dangerTarget != null)
				cachedDetected = dangerTarget.GetComponentInParent<IDetected>();
		}

		public void EnterState(HumainBrain humainBrain)
		{
			vision = humainBrain.GetAptitude<VisionCone>();
			//brainPnj.Patience.AddOrRemovePatience(0.5f);
			Debug.Log(nameof(IntrigueState));
			humainBrain.Agent.updateRotation = false;
			humainBrain.Agent.SetDestination(targetPosition);
		}

		public void UpdateState(HumainBrain humainBrain)
		{
			if (vision != null && cachedDetected != null && vision.CanSee(cachedDetected))
			{
				humainBrain.PnjGoTo(new ChaseState(cachedDetected));
				return; 
			}
			
			Vector3 direction = humainBrain.transform.position - targetPosition;
			direction.y = 0;
			
			if (sondTarget != null && sondTarget.Transform != null)
			{
				targetPosition = sondTarget.Transform.position;
				humainBrain.Agent.SetDestination(targetPosition);
			}
			
			if (direction.sqrMagnitude > 0.001f)
			{
				Quaternion targetRotation = Quaternion.LookRotation(direction.normalized) * Quaternion.Euler(0, 180, 0);
				humainBrain.transform.rotation = Quaternion.Slerp(humainBrain.transform.rotation, targetRotation, Time.deltaTime * 5f);
			}
			
			if (!humainBrain.Agent.pathPending && humainBrain.Agent.remainingDistance < 0.2f /*&& brainPnj.Patience.CurrentPatienceType >= PnjPatience.PatienceType.Anxious*/)
				humainBrain.PnjGoTo(new SearchState(humainBrain,targetPosition));

			if (targetPosition == null)
			{
				humainBrain.PnjGoTo((new PatrolState(humainBrain)));
			}
			
		}

		public void ExitState(HumainBrain humainBrain)
		{
			humainBrain.Agent.updateRotation = true;
		}
	}
}