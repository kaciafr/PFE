using System;
using System.Collections.Generic;
using Goblfin.Player.States;
using Goblfin.PnjSystem.Routine;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin.PnjSystem
{
	public class HumainBrain : BrainPnj
	{
		#region Settings
		private ProblemAttraction findProblem;
		private IPnjStates pendingRequest;
		private float targetSpeed;
		
		public event Action<IPnjStates> OnStatesChanged;

		#endregion
		private void Start()
		{
			PnjGoTo(new PatrolState(this));
			KillZone.enabled =  false;
		}
		private void OnEnable()
		{
			PnjRegistry.Register(this);
		}
		private void OnDisable()
		{
			PnjRegistry.Unregister(this);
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

			VisionCone look = GetAptitude<VisionCone>();
			if (look == null) return false;

			IReadOnlyList<HumainBrain> all = PnjRegistry.All;
			for (int i = 0; i < all.Count; i++)
			{
				HumainBrain other = all[i];
				if (other == this) continue;

				if (look.SeeFriendChasing(other))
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