using System;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
    public class AuditionCast : DetectionSense
    {
        [Header("Réglages de la portée de l'audition")]
        [Tooltip("Rayon proche : une cible ici déclenche une alerte immédiate.")]
        [Range(1, 60)]
        [field: SerializeField] public float DangerHearingRadius { get; private set; } = 5f;

        [Tooltip("Rayon large : une cible ici est simplement entendue.")]
        [Range(1, 60)]
        [field: SerializeField] public float HearingRadius { get; private set; } = 10f;

        public event Action<ISondDetected, Transform > OnHearAlerte;  
        

        protected override void Scan()
        {
	        detectedTargets.Clear();
   
	        var target = FindTargetInRadius<ISondDetected>(DangerHearingRadius, out var dangerTarget);
	        if (target == null) return;
	        Remember(dangerTarget);
	        OnHearAlerte?.Invoke(target, dangerTarget);
	        
        }

        protected override void OnDrawGizmos()
        {
            Vector3 origin = SensorOrigin;

            /*Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(origin, HearingRadius);*/

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(origin, DangerHearingRadius);

            base.OnDrawGizmos(); 
        }
    }
}