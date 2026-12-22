using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class PointTime : MonoBehaviour
    {
        [field: SerializeField] public Quaternion TargetRotation{ get; private set; }
        [field: SerializeField] public float MinTime { get; set; }
        [SerializeField] private string targetAnimName;
        [SerializeField] private float animDuration = 2f;      
        [SerializeField] private InteractPoint interactPoint;

        private bool interacted;

        public float AnimDuration => animDuration;
        public string AnimationName => targetAnimName;

        public void Finish(BrainPnj pnj)
        {
            if (interacted || interactPoint == null || pnj == null) return;
            interacted = true;
            interactPoint.Interact(pnj);
        }
    }
}