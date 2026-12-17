using UnityEngine;
 namespace Goblfin.PnjSystem
{
	public class FollowFriend : IPnjStates
	{
		private HumainBrain friend;
		public StatePriority Priority => StatePriority.Following;
		public float AgentSpeed { get; set;}

		public FollowFriend(HumainBrain friend)
		{
			this.friend = friend;
		}

		public void EnterState(BrainPnj brainPnj)
		{
			AgentSpeed = brainPnj.Data.GuardChaseSpeed;
			brainPnj.Agent.SetDestination(friend.transform.position);
		}

		public void UpdateState(BrainPnj brainPnj)
		{
			if(friend.PnjStates is not ChaseState)
				brainPnj.PnjGoTo(new PatrolState(brainPnj));
		}

		public void ExitState(BrainPnj brainPnj)
		{
		}
	}
}