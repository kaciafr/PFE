using System.Collections.Generic;
using Goblfin.PnjSystem.Data;
using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Runtime;
using Goblfin.PnjSystem.Visuel;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin.PnjSystem
{
	public abstract class BrainPnj : MonoBehaviour
	{
		[Header("Settings")]
		[field:SerializeField] public Transform HouseTransform {get; private set;}
		[field:SerializeField] public List<PointTime> RoutinePattern {get; private set;} = new List<PointTime>();
		[field:SerializeField] public Animator Animator {get; private set;}
		[field:SerializeField] public bool IsAlertedBySound {get; private set;}
		[field: SerializeField] public PnjData Data{get; private set;}
		
		[SerializeField] private GameObject lootPrefab;
		[SerializeField] private GameObject equipementDespauwn;

		public NavMeshAgent Agent {get; private set;}
		public AuditionCast Audition {get; private set;}
		public VisionCone Vision {get; private set;}
		public KillZone KillZone {get; private set;}
		public Move Move {get; private set;}

		public IPnjStates PnjStates => stateMachine?.Current;

		[SerializeField, Min(0.02f)] private float thinkInterval = 0.2f;

		private readonly List<PnjAptitude> aptitudes = new List<PnjAptitude>();
		private PnjStateMachine stateMachine;
		private float soundAlertTimer;
		private float thinkTimer;
		private bool resumePatrol;
		public IPnjAnimation Animation { get; private set; }

		/// <summary>Garde, état précédent et nouvel état. Un état peut être nul au démarrage ou à l'arrêt.</summary>
		public event System.Action<BrainPnj, IPnjStates, IPnjStates> StateChanged;

		
		protected abstract IPnjStates CreateDefaultState();
		protected virtual IPnjStates ReactToSight(IDetected target) => null;
		protected virtual IPnjStates ReactToSound(ISondDetected target, Transform source) => null;
		protected virtual void Think() { }
		
		protected virtual void Awake()
		{
			stateMachine = new PnjStateMachine(this);
			Animation = new PnjAnimation(Animator);
			var loot = new PnjLoot(lootPrefab, equipementDespauwn);
			stateMachine.StateChanged += AlertManager.OnStateChanged;
			stateMachine.StateChanged += loot.OnStateChanged;
			stateMachine.StateChanged += (guard, previous, current) => StateChanged?.Invoke(guard, previous, current);
			GetComponents(aptitudes);
			foreach (PnjAptitude aptitude in aptitudes)
				aptitude.Init(this);
			
			Agent = GetComponent<NavMeshAgent>();
			Audition = GetAptitude<AuditionCast>();
			Vision = GetAptitude<VisionCone>();
			KillZone = GetAptitude<KillZone>();
			Move = GetAptitude<Move>();
			if (Data == null || Agent == null || Move == null || Animator == null)
			{
				Debug.LogError($"{name} : Data, NavMeshAgent, Move et Animator sont requis.", this);
				enabled = false;
			}

		}

		protected virtual void Start()
		{
			thinkTimer = UnityEngine.Random.Range(0f, thinkInterval);
			PnjGoTo(CreateDefaultState());
			if (KillZone != null) KillZone.enabled = false;
		}

		protected virtual void OnEnable()
		{
			if (resumePatrol)
			{
				resumePatrol = false;
				PnjGoTo(CreateDefaultState());
			}
			else if (PnjStates != null) AlertManager.OnStateChanged(this, null, PnjStates);
			if (Vision != null) Vision.OnTargetSeen += HandleTargetSeen;
			if (Audition != null) Audition.OnHearAlerte += HandleTargetSound;
		}

		protected virtual void OnDisable()
		{
			if (Vision != null) Vision.OnTargetSeen -= HandleTargetSeen;
			if (Audition != null) Audition.OnHearAlerte -= HandleTargetSound;
			
			if (PnjStates is FindAResolveState or ResolveState or UnBlockObjectState)
			{
				stateMachine.Clear();
				resumePatrol = true;
			}
			Communication.EndAction(this);
			AlertManager.UnRegisterAlert(this);
		}

		protected virtual void Update()
		{
			if (PnjStates is not KoState && !Move.Ready)
			{
				if (PnjStates is FindAResolveState or ResolveState or UnBlockObjectState)
					PnjGoTo(CreateDefaultState());
				return;
			}
			if (IsAlertedBySound)
			{
				soundAlertTimer -= Time.deltaTime;
				if (soundAlertTimer <= 0f) IsAlertedBySound = false;
			}

			thinkTimer -= Time.deltaTime;
			if (thinkTimer <= 0f)
			{
				thinkTimer = thinkInterval;
				Think();
			}
			stateMachine.Update();
		}

		public T GetAptitude<T>() where T : PnjAptitude
		{
			foreach (PnjAptitude aptitude in aptitudes)
				if (aptitude is T match) return match;
			return null;
		}

		public bool CanEnter(StatePriority priority) => stateMachine.CanEnter(priority);
		public void RequestState(IPnjStates state) => stateMachine.RequestState(state);
		public void ForceState(IPnjStates state) => stateMachine.ForceState(state);
		public void PnjGoTo(IPnjStates state) => stateMachine.PnjGoTo(state);

		public void TriggerSoundAlert(float duration = 2f)
		{
			IsAlertedBySound = true;
			soundAlertTimer = duration;
		}

		private void HandleTargetSeen(Vector3 pos, IDetected target)
		{
			if (!Move.Ready) return;
			if (target is not Component component || !component || !CanEnter(StatePriority.Suspicious)) return;
			IPnjStates reaction = ReactToSight(target);
			if (reaction != null) RequestState(reaction);
		}

		private void HandleTargetSound(ISondDetected target, Transform source)
		{
			if (!Move.Ready) return;
			if (target is not Component component || !component || target.Transform == null) return;
			TriggerSoundAlert(3f);
			if (!CanEnter(StatePriority.Intrigue)) return;
			IPnjStates reaction = ReactToSound(target, source);
			if (reaction != null) RequestState(reaction);
		}
	}
}