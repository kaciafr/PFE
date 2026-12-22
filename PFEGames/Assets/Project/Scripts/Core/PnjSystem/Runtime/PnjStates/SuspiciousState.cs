using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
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
			meter = brainPnj.Vision != null ? brainPnj.Vision.CreateMeter() : null;
			brainPnj.Move.Stop();
			AgentSpeed = brainPnj.Data.GuardPatrolSpeed;
		}

		public void UpdateState(BrainPnj brainPnj)
		{
			VisionCone vision = brainPnj.Vision;
			if (vision == null || meter == null)
			{
				brainPnj.PnjGoTo(new PatrolState(brainPnj));
				return;
			}

			if (vision.CanSee(target))
			{
				float distFactor = MathGame.GetDistanceFactor(target.transform, vision.SensorOrigin,vision.ViewRadius);
				float angleFactor = MathGame.GetAngleFactor(target.transform,brainPnj.transform,vision.SensorOrigin,vision.ViewAngle);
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