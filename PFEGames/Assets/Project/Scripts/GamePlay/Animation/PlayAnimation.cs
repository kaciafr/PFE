using Goblfin.PnjSystem;
using Goblfin.PnjSystem.Runtime;
using UnityEngine;

namespace Goblfin.Gameplay.Animation
{
	public class PlayAnimation : MonoBehaviour
	{
		[SerializeField] private HumainBrain humainBrain;
		[SerializeField] private Animator animator;
		private float currentSpeed;
		private ThrowThingsManager thrower;
		private KillZone killZone;

		private void Start()
		{
			killZone = humainBrain.GetAptitude<KillZone>();
			thrower = humainBrain.GetAptitude<ThrowThingsManager>();
		}
		
		private void Update()
		{
			animator.SetFloat("Speed", humainBrain.Agent.velocity.magnitude, 0.15f, Time.deltaTime);
		}
		
		public void AnimationEvent_ThrowStone()
		{
			if (thrower != null)
			{
				thrower.TryThrow(thrower.TargetPos);
			}
		}
		
	}
}
