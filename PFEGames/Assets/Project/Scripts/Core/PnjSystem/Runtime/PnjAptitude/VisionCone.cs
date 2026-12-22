using System;
using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Runtime;
using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
	public class VisionCone : DetectionSense
	{
		[Header("Field of view settings")]
		[field: SerializeField] public float ViewRadius { get; private set; } = 10f;
		[field: SerializeField][Range(0, 360)] public float ViewAngle { get; private set; } = 90f;
		[SerializeField] private float contactDistance = 0.2f;

		
		[Header("Détection progressive")]
		[SerializeField] private float fillSpeed = 0.6f;
		[SerializeField] private float decaySpeed = 0.25f;
		[SerializeField, Range(0f, 1f)] private float minFactor = 0.7f;
		[SerializeField] private float soundAlertMultiplier = 2.5f;
		
		private float currentMinFactor;
		private VisionMeter meter;
		private float lastScanTime;
		private bool isSeeing;
		private IDetected checkedTarget;
		private float nextSightCheck;
		private bool visible;
		private float viewCosine;

		public VisionMeter CreateMeter() => new VisionMeter(fillSpeed, decaySpeed);
		public event Action<Vector3, IDetected> OnTargetSeen;
		public event Action<Vector3> Target;
		public event Action LostTarget;
		
		protected override void OnEnable()
		{
			currentMinFactor = minFactor;
			checkedTarget = null;
			viewCosine = Mathf.Cos(ViewAngle * 0.5f * Mathf.Deg2Rad);
			isSeeing = false;
			meter ??= CreateMeter();
			meter.Reset();                                          
			lastScanTime = Time.time;
			base.OnEnable();
		}
		public bool CanSee(IDetected target)
		{
			
			if (!isActiveAndEnabled || target is not Component component || !component || !component.gameObject.activeInHierarchy)
				return false;
			if (ReferenceEquals(target, checkedTarget) && Time.time < nextSightCheck) return visible;
			checkedTarget = target;
			nextSightCheck = Time.time + Mathf.Clamp(scanInterval, 0.01f, 0.1f);
			visible = CanSeePoint(target.transform.position + Vector3.up * 1.2f);
			return visible;
		}

		public bool SeeFriendChasing(HumainBrain friend)
		{
			if (friend == null || friend.PnjStates is not ChaseState) return false;
			return CanSeePoint(friend.transform.position + Vector3.up * 1.2f, friend.transform);
		}

		public bool CanSeePoint(Vector3 targetPos, Transform ignore = null)
		{
			Vector3 origin = SensorOrigin;
			Vector3 toTarget = targetPos - origin;
			float squared = toTarget.sqrMagnitude;
			if (squared > ViewRadius * ViewRadius) return false;
			float dist = Mathf.Sqrt(squared);
			if (dist < 0.0001f) return true;

			Vector3 dir = toTarget / dist;
			if (!PassesFilter(dir, dist)) return false;

			if (Physics.Raycast(origin, dir, out RaycastHit hit, dist, obstacleMask))
			{
				if (ignore == null || !hit.transform.IsChildOf(ignore))
					return false;
			}
			return true;
		}
		protected override void Scan()
		{
			
			float dt = Mathf.Min(Time.time - lastScanTime, 0.25f);
			lastScanTime = Time.time;

			detectedTargets.Clear();
			// La poursuite vérifie déjà sa cible. Conserver les scans si un observateur en dépend.
			if (humainBrain != null && humainBrain.PnjStates is ChaseState or ThrowState or KoState
			    && Target == null && LostTarget == null)
			{
				meter.Decrease(dt);
				isSeeing = false;
				return;
			}

			var target = FindTargetInRadius<IDetected>(ViewRadius, out var targetTransform);
			if (target != null)
			{
				Remember(targetTransform);

				float dist = Vector3.Distance(SensorOrigin, target.transform.position);

				float noiseBonus = (humainBrain != null && humainBrain.IsAlertedBySound) ? soundAlertMultiplier : 1f;

				if (dist <= contactDistance)
					meter.Contact();
				else
					meter.IncreaseFromDetection(
						Mathf.Lerp(currentMinFactor, 1f,
							Mathf.Clamp01(1f - dist / Mathf.Max(ViewRadius, 0.0001f))),
						Mathf.Lerp(currentMinFactor, 1f,
							MathGame.GetAngleFactor(target.transform, transform, SensorOrigin, ViewAngle)),
						dt * target.speed * noiseBonus);
			}
			else
			{
				meter.Decrease(dt);
			}
			
			if (currentMinFactor <= 0.02f) 
			{
				meter.Decrease(dt); 
				return;
			}
			if ( target != null && meter.Value >= 1f)
				OnTargetSeen?.Invoke(LastPos, target);
			
			if (target != null && !isSeeing)
			{
				isSeeing = true;
				Target?.Invoke(target.transform.position);
			}
			else if (target == null && isSeeing)
			{
				isSeeing = false;
				LostTarget?.Invoke();
			}
		}
		
		protected override bool PassesFilter(Vector3 dirToTarget, float distToTarget)
		{
			Vector3 forward = transform.forward;
			float dot = forward.x * dirToTarget.x + forward.z * dirToTarget.z;
			float lengthSquared = (forward.x * forward.x + forward.z * forward.z)
			                    * (dirToTarget.x * dirToTarget.x + dirToTarget.z * dirToTarget.z);
			if (lengthSquared < 1e-10f) return ViewAngle > 0f;
			return dot > viewCosine * Mathf.Sqrt(lengthSquared);
		}
		protected override void OnDrawGizmos()
		{
			Vector3 origin = SensorOrigin;

			Gizmos.color = Color.yellow;
			Gizmos.DrawWireSphere(origin, ViewRadius);

			Vector3 leftBoundary = MathGame.DirFromAngle(-ViewAngle / 2f,this.transform);
			Vector3 rightBoundary = MathGame.DirFromAngle(ViewAngle / 2f,this.transform);

			Gizmos.DrawLine(origin, origin + leftBoundary * ViewRadius);
			Gizmos.DrawLine(origin, origin + rightBoundary * ViewRadius);

			Gizmos.color = Color.red;
			foreach (Transform target in detectedTargets)
			{
				if (target != null)
					Gizmos.DrawLine(origin, target.position);
			}
		}

		public void VisionNerf()
		{
			currentMinFactor = 0; 
		}

		public void VisionNormal()
		{
			currentMinFactor = minFactor;
		} 
		public void PersonalVisionValue(float value) => currentMinFactor = value;

	}
}