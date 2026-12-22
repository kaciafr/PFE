using System.Collections.Generic;
using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Runtime;
using UnityEngine;

namespace Goblfin.PnjSystem
{
	public class HumainBrain : BrainPnj
	{

		private ProblemAttraction findProblem;

		protected override void Awake()
		{
			base.Awake();
			findProblem = GetAptitude<ProblemAttraction>();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (isActiveAndEnabled) PnjRegistry.Register(this);
		}

		protected override void OnDisable()
		{
			PnjRegistry.Unregister(this);
			base.OnDisable();
		}

		protected override void Think()
		{
			base.Think();
			if (findProblem != null
			    && CanEnter(StatePriority.Resolve)  
			    && Communication.IsFree
			    && findProblem.TryFindProblem(out ElementSimulation element, out TypeOfProblem type)
			    && Communication.TryTake(this))
			{
				RequestState(new FindAResolveState(element, type));
				return;
			}
			if (CanEnter(StatePriority.Following) && TryFindChasingFriend(out HumainBrain friend))
				RequestState(new FollowFriend(friend));
			
		}
		private bool TryFindChasingFriend(out HumainBrain friend)
		{
			friend = null;

			if (Vision == null || !Vision.isActiveAndEnabled) return false;

			IReadOnlyList<HumainBrain> pursuing = PnjRegistry.Pursuing;
			for (int i = 0; i < pursuing.Count; i++)
			{
				HumainBrain other = pursuing[i];
				if (other == null || !other.isActiveAndEnabled || other == this) continue;

				if (Vision.SeeFriendChasing(other))
				{
					friend = other;
					return true;
				}
			}
			return false;
		}
		protected override IPnjStates CreateDefaultState() => new PatrolState(this);
		protected override IPnjStates ReactToSight(IDetected target) => new SurpriseState(target);
		protected override IPnjStates ReactToSound(ISondDetected target, Transform source) => new IntrigueState(target, source);
	}
}