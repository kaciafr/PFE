using System;
using System.Collections.Generic;
using Goblfin.Player.States;
using Goblfin.PnjSystem.Routine;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin.PnjSystem
{
	public class BrainPnj : RagDoll
	{
		#region Settings
		[Header("Settings")]
		[field:SerializeField] public Transform HouseTransform {get; private set;}
		[field:SerializeField] public List<PointTime> RoutinePattern {get; private set;} = new List<PointTime>();
		[field:SerializeField] public Animator Animator {get; private set;}
		[field:SerializeField, HideInInspector] public NavMeshAgent Agent {get; private set;}
		[Header("Aptitude")]
		[field:SerializeField, HideInInspector] public AuditionCast Audition {get; private set;}
		[field:SerializeField, HideInInspector] public VisionCone Vision {get; private set;}
		[field:SerializeField, HideInInspector] public KillZone KillZone {get; private set;}
		[field:SerializeField]  public bool IsAlertedBySound {get; private set;} = false;
		
		
		private Rigidbody[] ragdollRigidbodies;
		private Collider mainCollider;
		private ProblemAttraction findProblem;
		private List<PnjAptitude> aptitudes = new List<PnjAptitude>();
		
		public IPnjStates PnjStates {get; private set;}
		private IPnjStates pendingRequest;
		private float soundAlertTimer = 0f;
		private float targetSpeed;
		
		public event Action<IPnjStates> OnStatesChanged;

		#endregion
		#region Configuration

		
		private void Awake()
		{
			Agent = GetComponent<NavMeshAgent>();
			ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
			mainCollider = GetComponent<Collider>();
			
			PnjAptitude[] found = GetComponents<PnjAptitude>();
			aptitudes.AddRange(found);
			foreach (PnjAptitude aptitude in aptitudes)
			{
				aptitude.Init(this);
			}
			
			Audition = GetAptitude<AuditionCast>();
			Vision = GetAptitude<VisionCone>();
			findProblem = GetAptitude<ProblemAttraction>();
			KillZone = GetAptitude<KillZone>();
		}
		
		private void Start()
		{
			PnjGoTo(new PatrolState(this));
			KillZone.enabled =  false;
		}
		
		public T GetAptitude<T>() where T : PnjAptitude
		{
			foreach (PnjAptitude aptitude in aptitudes)
			{
				if (aptitude is T match)
					return match;
			}
			return null;
		}
		
		private void OnEnable()
		{
			PnjRegistry.Register(this);
			Vision.OnTargetSeen += HandleTargetSeen;
			Audition.OnHearAlerte += HandleTargetSound;
		}
		private void OnDisable()
		{
			Vision.OnTargetSeen -= HandleTargetSeen;
			Audition.OnHearAlerte -= HandleTargetSound;
			PnjRegistry.Unregister(this);
		}

		#endregion
		private void Update()
		{
			if (IsAlertedBySound)
			{
				soundAlertTimer -= Time.deltaTime;
				if (soundAlertTimer <= 0f)
				{
					IsAlertedBySound = false;
				}
			}
			PnjStates.UpdateState(this);
			UpdateSpeed();
		}
		private void FixedUpdate()
		{
			if (findProblem != null
			    && CanEnter(StatePriority.Resolve)  
			    && Communication.IsFree
			    && findProblem.TryFindProblem(out ElementSimulation element, out TypeOfProblem type)
			    && Communication.TryTake(this) && this.PnjStates is not ScareState)
			{
				RequestState(new FindAResolveState(element, type));
				return;
			}
			if (CanEnter(StatePriority.Following) && TryFindChasingFriend(out BrainPnj friend))
				RequestState(new FollowFriend(friend));
			
		}
		#region StateMachinManagement
		
		public void PnjGoTo(IPnjStates state)
		{
			PnjStates?.ExitState(this);
			PnjStates = state;
			targetSpeed = state.AgentSpeed;    
			PnjStates?.EnterState(this);
			OnStatesChanged?.Invoke(PnjStates);
		}
		
		private bool CanEnter(StatePriority priority) => priority > PnjStates.Priority;

		public void RequestState(IPnjStates requested)
		{
			if (pendingRequest == null || requested.Priority > pendingRequest.Priority)
				pendingRequest = requested;
			ApplyPendingRequest();
		}
  
		public void ForceState(IPnjStates state)
		{
			pendingRequest = null;
			PnjGoTo(state);
		}

		private void ApplyPendingRequest()
		{
			if (pendingRequest == null) return;

			IPnjStates requested = pendingRequest;
			pendingRequest = null;

			if (CanEnter(requested.Priority))
				PnjGoTo(requested);
		}
		#endregion
		#region PnjAptitude
		
		public void TriggerSoundAlert(float duration = 2f)
		{
			IsAlertedBySound = true;
			soundAlertTimer = duration;
		}
		
		private void HandleTargetSeen(Vector3 pos, IDetected target)
		{
			if (!CanEnter(StatePriority.Suspicious)) return;
			RequestState(new SurpriseState(target));
		}
		private void HandleTargetSound(ISondDetected target, Transform source)
		{
			TriggerSoundAlert(3f);
			
			if (!CanEnter(StatePriority.Intrigue)) return;
			RequestState(new IntrigueState(target, source));
		}
		private bool TryFindChasingFriend(out BrainPnj friend)
		{
			friend = null;

			VisionCone look = GetAptitude<VisionCone>();
			if (look == null) return false;

			IReadOnlyList<BrainPnj> all = PnjRegistry.All;
			for (int i = 0; i < all.Count; i++)
			{
				BrainPnj other = all[i];
				if (other == this) continue;

				if (look.SeeFriendChasing(other))
				{
					friend = other;
					return true;
				}
			}
			return false;
		}
		private void UpdateSpeed()
		{
			if (!Agent.enabled) return;

			float rate = targetSpeed > Agent.speed ? 3 : 8;
			Agent.speed = Mathf.MoveTowards(Agent.speed, targetSpeed, rate * Time.deltaTime);
		}
		#endregion
	}
}