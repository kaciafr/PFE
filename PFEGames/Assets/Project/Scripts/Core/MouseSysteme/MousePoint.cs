using UnityEngine;

namespace Goblfin
{
    public class MousePoint : MonoBehaviour
    {
        public MouseBeam Beam { get; private set; }
        public Vector3 Position { get; private set; }

        private void Awake()
        {
            Beam = GetComponentInParent<MouseBeam>();
            Position = transform.position;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(transform.position, 0.1f);
        }
    }
}