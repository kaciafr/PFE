using System.Collections.Generic;
using UnityEngine;

namespace Goblfin
{
    public class FireSource : MonoBehaviour
    {
        public static readonly List<FireSource> Active = new List<FireSource>();

        [SerializeField] private float heatPerSecond;
        [SerializeField] private float fearRadius = 3f;

        public float FearRadius => fearRadius;
        public Vector3 Position => transform.position;

        private void OnEnable()
        {
            Active.Add(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        private void OnTriggerStay(Collider other)
        {
            ElementSimulation elementSimulation = other.GetComponent<ElementSimulation>();

            if (elementSimulation != null)
            {
                elementSimulation.AddHeat(heatPerSecond * 0.3f);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, fearRadius);
        }
    }
}