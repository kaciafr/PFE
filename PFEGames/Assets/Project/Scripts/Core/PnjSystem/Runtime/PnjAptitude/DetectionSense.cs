using System.Collections.Generic;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
    public abstract class DetectionSense : PnjAptitude
    {
        [Header("Filtrage commun")]
        [SerializeField] protected LayerMask targetMask;
        [SerializeField] protected LayerMask obstacleMask;

        [Header("Décalage du capteur")]
        [Tooltip("Décalage local du point d'origine du sens (ex: hauteur des yeux).")]
        [SerializeField] protected Vector3 sensorOffset;

        [Header("Cadence de scan")]
        [SerializeField] protected float scanInterval = 0.05f;

        [Header("Mémoire")]
        [SerializeField] protected List<Transform> detectedTargets = new List<Transform>();
        [field: SerializeField] public Vector3 LastPos { get; protected set; }

        
        public Vector3 SensorOrigin => transform.position + transform.TransformDirection(sensorOffset);

        private Collider[] hits = new Collider[16];
        private float nextScan;

        protected virtual void OnEnable()
        {
            nextScan = Time.time + Random.Range(0f, scanInterval);
        }

        protected void Update()
        {
            if (Time.time < nextScan || (humainBrain != null && !humainBrain.isActiveAndEnabled)) return;
            nextScan = Time.time + Mathf.Max(0.01f, scanInterval);
            Scan();
        }

        protected abstract void Scan();

        protected T FindTargetInRadius<T>(float radius, out Transform target, bool children = false)
            where T : class
        {
            Vector3 origin = SensorOrigin;
            int count;
            // Une requête pleine peut avoir tronqué les résultats. Agrandir et recommencer.
            while ((count = Physics.OverlapSphereNonAlloc(origin, radius, hits, targetMask)) == hits.Length)
                System.Array.Resize(ref hits, hits.Length * 2);

            T result = null;
            target = null;
            for (int i = 0; i < count; i++)
            {
                Transform candidate = hits[i].transform;
                Vector3 offset = candidate.position - origin;
                float distance = offset.magnitude;
                if (distance < 0.0001f) continue;
                Vector3 direction = offset / distance;
                if (!PassesFilter(direction, distance)) continue;
                T component = children ? candidate.GetComponentInChildren<T>() : candidate.GetComponentInParent<T>();
                if (component == null || Physics.Raycast(origin, direction, distance, obstacleMask)) continue;
                target = candidate;
                result = component;
                break;
            }
            System.Array.Clear(hits, 0, count);
            return result;
        }

        protected virtual bool PassesFilter(Vector3 dirToTarget, float distToTarget) => true;

        
        protected void Remember(Transform target)
        {
            detectedTargets.Add(target);
            LastPos = target.position;
        }

        protected virtual void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            foreach (Transform target in detectedTargets)
            {
                if (target != null)
                    Gizmos.DrawLine(SensorOrigin, target.position);
            }
        }
    }
}