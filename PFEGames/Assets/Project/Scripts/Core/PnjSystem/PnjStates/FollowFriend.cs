using UnityEngine;
 namespace Goblfin.PnjSystem
{
	public class FollowFriend : IPnjStates
	{
		private HumainBrain friend;
		public StatePriority Priority => StatePriority.Following;
		public float AgentSpeed => GameMetrix.GuardChaseSpeed;

		public FollowFriend(HumainBrain friend)
		{
			this.friend = friend;
		}

		public void EnterState(HumainBrain humainBrain)
		{
			humainBrain.Agent.SetDestination(friend.transform.position);
		}

		public void UpdateState(HumainBrain humainBrain)
		{
			if(friend.PnjStates is not ChaseState)
				humainBrain.PnjGoTo(new PatrolState(humainBrain));
		}

		public void ExitState(HumainBrain humainBrain)
		{
		}
	}
}