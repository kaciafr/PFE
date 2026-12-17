using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
	public class SuspiciousState : IPnjStates
	{
		public StatePriority Priority =>  StatePriority.NullPriority;
		private VisionMeter meter;
		private IDetected target;
		public float AgentSpeed { get; set; }
		
		public SuspiciousState(IDetected target)
		{
			this.target = target;
		}
		
		public void EnterState(BrainPnj brainPnj)
		{
			meter.Reset();
			AgentSpeed = brainPnj.Data.GuardPatrolSpeed;
		}

		public void UpdateState(BrainPnj brainPnj)
		{
			VisionCone vision = brainPnj.GetAptitude<VisionCone>();
			if (vision == null) return;

			if (vision.CanSee(target))
			{
				float distFactor = MathGame.GetDistanceFactor(target.transform, target.transform.position,vision.ViewRadius);
				float angleFactor = MathGame.GetAngleFactor(target.transform,brainPnj.transform,target.transform.position,vision.ViewAngle);
				meter.IncreaseFromDetection(distFactor, angleFactor, Time.deltaTime);
			}
			else
			{
				meter.Decrease(Time.deltaTime);
			}

			if (meter.Value >= 1f)
			{
				brainPnj.PnjGoTo(new SurpriseState(target));
			}
			else if (meter.Value <= 0f)
			{
				brainPnj.PnjGoTo(new PatrolState(brainPnj));
			}
			
		}

		public void ExitState(BrainPnj brainPnj)
		{
		}
	}
}