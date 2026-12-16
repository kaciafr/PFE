using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
	public class ResolveBrokeProblemState : IPnjStates
	{
		public StatePriority Priority => StatePriority.Resolve;
		public float AgentSpeed => GameMetrix.GuardChaseSpeed;
		private readonly ElementSimulation problem;
		private bool isResolving;
		private ResolveProblem resolveAptitude;
		public ResolveBrokeProblemState(ElementSimulation problem)
		{
			this.problem = problem;
		}
		public void EnterState(HumainBrain humainBrain)
		{
			Debug.Log("Broke state entered");
			humainBrain.Animator.SetBool("ResolveAction", isResolving);
			humainBrain.Agent.SetDestination(problem.transform.position);
			resolveAptitude = humainBrain.GetAptitude<ResolveProblem>();
			
		}
		public void UpdateState(HumainBrain humainBrain)
		{
			if (problem == null || problem.CurrentState is not BurningState)
			{
				humainBrain.PnjGoTo(new PatrolState(humainBrain));
				return;
			}
			
			if(resolveAptitude == null)
			{
				humainBrain.PnjGoTo(new PatrolState(humainBrain));
				return;
			}

			if (resolveAptitude.CloseToTheProbleme(problem))
			{
				if (isResolving)
				{
					FaceFire(humainBrain);
					isResolving = false;
					resolveAptitude.Resolve(problem);
					humainBrain.Agent.SetDestination(problem.transform.position);
				}
				return;
			}

			if (!isResolving)
			{
				isResolving = true;
			}
			FaceFire(humainBrain);
		}

		public void ExitState(HumainBrain humainBrain)
		{
		}
		
		private void FaceFire(HumainBrain humainBrain)
		{
			Vector3 dir = problem.transform.position - humainBrain.transform.position;
			dir.y = 0f;
			if (dir.sqrMagnitude < 0.001f) return;

			humainBrain.transform.rotation = Quaternion.RotateTowards(
				humainBrain.transform.rotation, Quaternion.LookRotation(dir), 360f *0.2f);
		}
	
	}
}