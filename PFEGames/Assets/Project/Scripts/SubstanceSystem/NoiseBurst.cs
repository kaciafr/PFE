using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin.TrapSystem
{
    [RequireComponent(typeof(SphereCollider))]
    public class NoiseBurst : MonoBehaviour, ISondDetected
    {
        [SerializeField] private float duration = 1.5f;

        public Transform Transform => transform;

        private void Awake()
        {
            int layer = LayerMask.NameToLayer("DistractiveSound");
            if (layer >= 0) gameObject.layer = layer;
            GetComponent<SphereCollider>().isTrigger = true;
        }

        private void Start() => Destroy(gameObject, duration);
    }
}
