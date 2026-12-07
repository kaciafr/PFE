using System;
using System.Collections.Generic;
using Goblfin.Player;
using UnityEngine;

namespace Goblfin
{
    public class MouseBeam : MonoBehaviour
    {
        public List<MousePoint> MousePoints { get; } = new List<MousePoint>();

        public event Action<PlayerManager> GobflinInZone; 
        public event Action GobflinOutZone; 
        
        public event Action<Transform> DangerInZone; 
        public event Action DangerOutZone; 
        
        private void Awake()
        {
            
            GetComponentsInChildren(true, MousePoints);
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.GetComponentInParent<FireSource>())
            {
                DangerInZone?.Invoke(other.transform);
                return;
            }

            if (other.gameObject.GetComponentInParent<PlayerManager>())
            {
                var player = other.gameObject.GetComponentInParent<PlayerManager>();
                GobflinInZone?.Invoke(player);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.GetComponentInParent<FireSource>())
            {
                DangerOutZone?.Invoke();
                return;
            }
            if (other.gameObject.GetComponentInParent<PlayerManager>())
            {
                var player = other.gameObject.GetComponentInParent<PlayerManager>();
                GobflinOutZone?.Invoke();
            }
        }
    }
}