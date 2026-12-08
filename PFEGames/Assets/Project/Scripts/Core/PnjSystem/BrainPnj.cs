using System;
using System.Collections.Generic;
using Goblfin.PnjSystem.Routine;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin.PnjSystem
{
	public class BrainPnj : RagDoll
	{
		#region Settings
		[SerializeField] private List<PnjAptitude> aptitudes = new List<PnjAptitude>();
		[field:SerializeField] public NavMeshAgent Agent {get; private set;}
		[field:SerializeField] public List<PointTime> RoutinePattern {get; private set;} = new List<PointTime>();
		public int currentStep;
		[field:SerializeField] public Animator Animator {get; private set;}
		public event Action<IPnjStates> OnStatesChanged;
	
		private Rigidbody[] ragdollRigidbodies;
		private Collider mainCollider;
		private ProblemAttraction findProblem;
		
		public IPnjStates PnjStates {get; private set;}
		private IPnjStates pendingRequest;

		[field:SerializeField] public AuditionCast Audition {get; private set;}
		[field:SerializeField] public VisionCone Vision {get; private set;}
		[field:SerializeField] public KillZone KillZone {get; private set;}
		//[field:SerializeField] public PnjPatience Patience {get; private set;}
		
		[field:SerializeField]  public bool isAlertedBySound = false;
		private float soundAlertTimer = 0f;
		#endregion
		#region Configuration

		private float targetSpeed;
		private void Awake()
		{
			Agent = GetComponent<NavMeshAgent>();

			ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
			mainCollider = GetComponent<Collider>();

			SetRagdollPhysics(false);

			PnjAptitude[] found = GetComponents<PnjAptitude>();
			aptitudes.AddRange(found);

			foreach (PnjAptitude aptitude in aptitudes)
			{
				aptitude.Init(this);
			}
		}
		
		private void Start()
		{
			PnjGoTo(new PatrolState(this));
			findProblem = GetAptitude<ProblemAttraction>();
			Vision = GetAptitude<VisionCone>();
			KillZone = GetAptitude<KillZone>();
			KillZone.enabled =  false;
			
			//Patience = GetAptitude<PnjPatience>();
			if (Vision == null)
			{
				Debug.Log("No vision found");
			}
			Audition = GetAptitude<AuditionCast>();
			if (Audition == null)
			{
				Debug.Log("No audition found");
			}
			Vision.OnTargetSeen += HandleTargetSeen;
			Audition.OnHearAlerte += HandleTargetSound;
			if (findProblem == null)
			{
				Debug.Log("IL MANQUE UN TRUC LA");
			}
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
			OnRagdoll += KoMode;
			OnWakeUp += DisableRagdollPhysics;
		}
		private void OnDisable()
		{
			Vision.OnTargetSeen -= HandleTargetSeen;
			Audition.OnHearAlerte -= HandleTargetSound;
			
			OnRagdoll -= KoMode;
			OnWakeUp -= DisableRagdollPhysics;
			PnjRegistry.Unregister(this);
		}

		#endregion
		#region Ragdoll
		private void DisableRagdollPhysics()
		{
			Agent.enabled = true;
			Transform hips = Animator.GetBoneTransform(HumanBodyBones.Hips);
			Vector3 hipsPos = hips.position;
			Quaternion hipsRot = hips.rotation;

			SetRagdollPhysics(false);

			if (NavMesh.SamplePosition(hipsPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
			{
				Agent.enabled = false;
				
				Quaternion yaw = Quaternion.Euler(0f, hipsRot.eulerAngles.y, 0f);
				transform.SetPositionAndRotation(hit.position, yaw);
		    
				hips.SetPositionAndRotation(hipsPos, hipsRot);

				Agent.Warp(hit.position);
			}
		}

		public void SetRagdollPhysics(bool enableRagdoll)
		{
			if (ragdollRigidbodies != null)
			{
				foreach (Rigidbody rb in ragdollRigidbodies)
					rb.isKinematic = !enableRagdoll;
			}

			if (mainCollider != null)
				mainCollider.enabled = !enableRagdoll;
		}
		#endregion
		private void Update()
		{
			if (isAlertedBySound)
			{
				soundAlertTimer -= Time.deltaTime;
				if (soundAlertTimer <= 0f)
				{
					isAlertedBySound = false;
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
			    && Communication.TryTake(this))
			{
				RequestState(new FindAResolveState(element, type));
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
		private void KoMode() => ForceState(new KoState());
		#endregion
		#region PnjAptitude
		
		public void TriggerSoundAlert(float duration = 2f)
		{
			isAlertedBySound = true;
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
		
		public void SetSpeedImmediate(float speed)
		{
			targetSpeed = speed;
			Agent.speed = speed;
		}
		#endregion

		public void VisionNerf()
		{
			throw new NotImplementedException();
		}

		public void VisionNormal()
		{
			throw new NotImplementedException();
		}
	}
}