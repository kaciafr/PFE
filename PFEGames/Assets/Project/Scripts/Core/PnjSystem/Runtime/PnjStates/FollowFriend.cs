using Goblfin.PnjSystem.Logic;

namespace Goblfin.PnjSystem.Runtime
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
			if (friend != null) brainPnj.Move.MoveTo(friend.transform.position);
		}

		public void UpdateState(BrainPnj brainPnj)
		{
			if (friend == null || !friend.isActiveAndEnabled || friend.PnjStates is not ChaseState)
				brainPnj.PnjGoTo(new PatrolState(brainPnj));
			else
				brainPnj.Move.Track(friend.transform.position);
		}

		public void ExitState(BrainPnj brainPnj)
		{
		}
	}
}