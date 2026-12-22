using System;
using Goblfin.CharactersSystem.Player;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
	public class KillZone : DetectionSense
	{
		[SerializeField] private float killRadius;
		public event Action OnDeath;
		
		protected override void Scan()
		{
			if(!this.enabled)return;
			
			detectedTargets.Clear();
			
			var victim = FindTargetInRadius<IDie>(killRadius, out _, children: true);
			if (victim == null) return;
			victim.Die();
			
			OnDeath?.Invoke();
		}
		
		protected override void OnDrawGizmos()
		{
			Vector3 origin = SensorOrigin;

			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(origin, killRadius);
			
			base.OnDrawGizmos(); 
		}
	}
}