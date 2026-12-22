using System;
using System.Collections;
using Goblfin.Data;
using Goblfin.PnjSystem.Utilities;
using PrimeTween;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime.PlayerSound
{
	public class FallingItems : MonoBehaviour, ISondDetected, IPrey
	{
		[SerializeField] private SphereCollider collider;
		[SerializeField] private ItemsData items;
		[SerializeField] private LayerMask groundMask;
		[SerializeField] private float maxDetectionRadius;
		[SerializeField] private float distanceMaxOfDetection;
		[SerializeField] private bool wasFalling;
		public Transform Transform => transform;
		private const float Gravity = 9.81f;
		private float height;
		[SerializeField] ActiveRagdoll ragdoll;
		[SerializeField] KillZone killZone;

		private Vector3 initialScale;
		private Sequence squashTween;

		public event Action FallImpact;

		private bool IsFalling => !MathGame.RayCastCheck(transform.position, Vector3.down,
			distanceMaxOfDetection, groundMask,
			out RaycastHit hit, Color.chartreuse);

		private void Awake()
		{
			initialScale = transform.localScale;
		}

		private void Start()
		{
			collider.enabled = false;
		}

		private void Update()
		{
			if (ragdoll != null)
				ragdoll.enabled = wasFalling;
			if (killZone != null)
				killZone.enabled = wasFalling;

			bool isFallingNow = IsFalling;

			if (isFallingNow && !wasFalling)
			{
				height = transform.position.y;
			}
			else if (!isFallingNow && wasFalling)
			{
				float fallDistance = height - transform.position.y;
				float impactForce = MathGame.CalculateImpactForce(fallDistance, Gravity, 0.3f, items.StoppingDistance);
				TriggerSoundDetection(impactForce);
			}

			wasFalling = isFallingNow;
		}

		private void TriggerSoundDetection(float force)
		{
			FallImpact?.Invoke();
			PlaySquashTween(force);

			if (collider == null)
				return;

			float radius = Mathf.Lerp(0, force, 0.3f);

			StartCoroutine(PulseCollider(radius));
		}

		private void PlaySquashTween(float force)
		{
			squashTween.Stop();
			transform.localScale = initialScale;

			float squashAmount = Mathf.Clamp(force * 0.1f, 0.5f, 1f);

			Vector3 squashedScale = new Vector3(
				initialScale.x * (1f + squashAmount * 1f),
				initialScale.y * (1f - squashAmount),
				initialScale.z * (1f + squashAmount * 1f)
			);

			squashTween = Sequence.Create().Chain(Tween.Scale(transform, endValue: squashedScale, duration: 0.1f, ease: Ease.OutQuad)).Chain(Tween.Scale(transform, endValue: initialScale, duration: 0.25f, ease: Ease.OutBack));
		}

		private IEnumerator PulseCollider(float radius)
		{
			collider.radius = radius;
			collider.enabled = true;
			collider.isTrigger = true;

			yield return new WaitForSeconds(1);

			collider.enabled = false;
			collider.radius = 0f;
		}

		public void Catches()
		{
			return;
		}
	}
}