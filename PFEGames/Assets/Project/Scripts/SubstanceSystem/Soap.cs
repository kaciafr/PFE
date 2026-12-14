using UnityEngine;

namespace Goblfin.TrapSystem
{
    [RequireComponent(typeof(Rigidbody))]
    public class Soap : MonoBehaviour, ICoatable
    {
        [SerializeField] private Renderer visual;
        [SerializeField] private float slideForce = 3f;
        [SerializeField] private float superMultiplier = 2f;
        [SerializeField] private Color superColor = new(1f, 0.85f, 0.2f);
        [SerializeField] private Color flammableColor = new(0.9f, 0.9f, 0.9f);

        public bool IsSuper { get; private set; }
        public bool IsFlammable { get; private set; }

        private Rigidbody body;
        private MaterialPropertyBlock block;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            block = new MaterialPropertyBlock();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (body.isKinematic) return;
            if (collision.collider.GetComponentInParent<ISlippable>() is not { } target) return;

            Vector3 direction = transform.position - collision.transform.position;
            direction.y = 0f;
            direction.Normalize();

            target.Slip(-direction);

            float force = slideForce * (IsSuper ? superMultiplier : 1f);
            body.AddForce(direction * force, ForceMode.Impulse);
        }

        public void Coat(Coating coating)
        {
            switch (coating)
            {
                case Coating.Oil when !IsSuper:
                    IsSuper = true;
                    SetColor(superColor);
                    break;
                case Coating.Flour when !IsFlammable:
                    IsFlammable = true;
                    SetColor(flammableColor);
                    break;
            }
        }

        private void SetColor(Color color)
        {
            if (visual == null) return;
            visual.GetPropertyBlock(block);
            block.SetColor("_BaseColor", color);
            visual.SetPropertyBlock(block);
        }
    }
}
