using Goblfin.PnjSystem.Logic;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
	public class SurpriseState : IPnjStates
	{
		public StatePriority Priority => StatePriority.Suspicious;
		public float AgentSpeed => 0;
		private float time;
		private IDetected target;

		public SurpriseState(IDetected target)
		{
			this.target = target;
		}
		public void EnterState(BrainPnj brainPnj)
		{
			time = 0;

			brainPnj.Move.Stop();
			brainPnj.Move.SetAutoRotation(false);
		}

		public void UpdateState(BrainPnj brainPnj)
		{
			if (target is not Component component || !component)
			{
				brainPnj.PnjGoTo(new PatrolState(brainPnj));
				return;
			}
			
			brainPnj.Move.Face(target.transform.position);
			
			time += Time.deltaTime;
			if (time >= brainPnj.Data.TimeToBeSurprise)
				brainPnj.PnjGoTo(new ChaseState(target));
		}

		public void ExitState(BrainPnj brainPnj)
		{
			brainPnj.Move.SetAutoRotation(true);
		}
	}
}