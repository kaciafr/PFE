using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
	public class ChaseState : IPnjStates
	{
		private IDetected target;
		private Vector3 lastKnownPosition;
		float nextReachCheck;
		private ThrowThingsManager thrower;

		public ChaseState(IDetected target)
		{
			this.target = target;
			lastKnownPosition = target.transform.position;
		}
		public StatePriority Priority => StatePriority.Chase;
		public float AgentSpeed => GameMetrix.GuardChaseSpeed;

		public void EnterState(HumainBrain humainBrain)
		{
			Debug.Log("Chase State");
			humainBrain.KillZone.enabled = true;
			thrower = humainBrain.GetAptitude<ThrowThingsManager>();
			nextReachCheck = Time.time + 0.5f;
		}

		public void UpdateState(HumainBrain humainBrain)
		{
			var canSee = humainBrain.Vision.CanSee(target);
			if (canSee)
			{
				lastKnownPosition = target.transform.position;

				if (Time.time >= nextReachCheck)
				{
					nextReachCheck = Time.time + 0.5f;

					if (thrower != null && thrower.RocksLeft > 0
					                    && thrower.InRange(lastKnownPosition)
					                    && !thrower.CanReach(lastKnownPosition))
					{
						humainBrain.PnjGoTo(new ThrowState(target));
						return;
					}
				}
				humainBrain.Agent.SetDestination(lastKnownPosition);
			}
			if (!canSee && !humainBrain.Agent.pathPending && humainBrain.Agent.remainingDistance < 0.2f)
				humainBrain.PnjGoTo(new SearchState(humainBrain,lastKnownPosition));
		}

		public void ExitState(HumainBrain humainBrain)
		{
			humainBrain.KillZone.enabled = false;
		}
	}
}