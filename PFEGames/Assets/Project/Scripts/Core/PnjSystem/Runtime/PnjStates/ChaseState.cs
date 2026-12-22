using Goblfin.PnjSystem.Logic;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
	public class ChaseState : IPnjStates
	{
		private IDetected target;
		private Vector3 lastKnownPosition;
		private float nextReachCheck;
		private bool wasVisible;
		private ThrowThingsManager thrower;

		public ChaseState(IDetected target)
		{
			this.target = target;
			lastKnownPosition = target.transform.position;
		}
		public StatePriority Priority => StatePriority.Chase;
		public float AgentSpeed { get; set;}
		public void EnterState(BrainPnj brainPnj)
		{
			AgentSpeed = brainPnj.Data.GuardChaseSpeed;
			brainPnj.Move.MoveTo(lastKnownPosition);
			wasVisible = true;
			if (brainPnj.KillZone != null) brainPnj.KillZone.enabled = true;
			thrower = brainPnj.GetAptitude<ThrowThingsManager>();
			nextReachCheck = Time.time + 0.5f;
		}

		public void UpdateState(BrainPnj brainPnj)
		{
			var canSee = target is Component component && component && brainPnj.Vision != null
			             && brainPnj.Vision.CanSee(target);
			if (canSee)
			{
				lastKnownPosition = target.transform.position;

				if (Time.time >= nextReachCheck)
				{
					nextReachCheck = Time.time + 0.5f;

					if (thrower != null && thrower.RocksLeft > 0
					                    && thrower.InRange(lastKnownPosition)
					                    && !brainPnj.Move.CanReach(lastKnownPosition))
					{
						brainPnj.PnjGoTo(new ThrowState(target));
						return;
					}
				}
				if (wasVisible) brainPnj.Move.Track(lastKnownPosition);
				else brainPnj.Move.MoveTo(lastKnownPosition);
			}
			else if (wasVisible)
			{
				// Le dernier échantillon peut être plus récent que le dernier chemin demandé.
				brainPnj.Move.MoveTo(lastKnownPosition);
			}
			else if (brainPnj.Move.PathFailed || brainPnj.Move.HasArrived)
				brainPnj.PnjGoTo(new SearchState(brainPnj, lastKnownPosition));
			wasVisible = canSee;
		}

		public void ExitState(BrainPnj brainPnj)
		{
			if (brainPnj.KillZone != null) brainPnj.KillZone.enabled = false;
		}
	}
}