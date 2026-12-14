using System.Collections.Generic;
using UnityEngine;

namespace Goblfin.TrapSystem
{
    public class FlourCloud : MonoBehaviour
    {
        [Header("Aveuglement")]
        [SerializeField] private float radius = 2.5f;
        [SerializeField] private float blindDuration = 4f;
        [SerializeField] private float lifeTime = 5f;

        [Header("Explosion (farine + feu)")]
        [SerializeField] private float explosionHeat = 2500f;
        [SerializeField] private float bigExplosionMultiplier = 2f;
        [SerializeField] private GameObject explosionVfx;
        [SerializeField] private NoiseBurst noisePrefab;

        private readonly Collider[] hits = new Collider[64];
        private readonly HashSet<Component> done = new();
        private bool exploded;

        private void Start()
        {
            done.Clear();
            int count = Physics.OverlapSphereNonAlloc(transform.position, radius, hits);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].GetComponentInParent<IBlindable>() is Component target && done.Add(target))
                    ((IBlindable)target).Blind(blindDuration);

                if (hits[i].GetComponentInParent<ICoatable>() is Component coatable && done.Add(coatable))
                    ((ICoatable)coatable).Coat(Coating.Flour);
            }

            Destroy(gameObject, lifeTime);
        }

        private void FixedUpdate()
        {
            if (exploded) return;

            int count = Physics.OverlapSphereNonAlloc(transform.position, radius, hits);
            for (int i = 0; i < count; i++)
            {
                ElementSimulation element = hits[i].GetComponentInParent<ElementSimulation>();
                if (element == null || !element.IsOnFire) continue;

                bool burningOil = element.GetComponent<OilPuddle>() != null;
                Explode(burningOil ? bigExplosionMultiplier : 1f);
                return;
            }
        }

        private void Explode(float power)
        {
            exploded = true;
            done.Clear();

            Vector3 center = transform.position;
            float range = radius * power;
            int count = Physics.OverlapSphereNonAlloc(center, range, hits);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].GetComponentInParent<ElementSimulation>() is { } element && done.Add(element))
                    element.AddHeat(explosionHeat * power);

                if (power > 1f && hits[i].GetComponentInParent<ISlippable>() is Component target && done.Add(target))
                    ((ISlippable)target).Slip(target.transform.position - center);
            }

            if (explosionVfx != null)
                Destroy(Instantiate(explosionVfx, center, Quaternion.identity), 3f);

            if (noisePrefab != null)
            {
                NoiseBurst noise = Instantiate(noisePrefab, center, Quaternion.identity);
                noise.transform.localScale = Vector3.one * power;
            }

            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, radius);
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawWireSphere(transform.position, radius * bigExplosionMultiplier);
        }
    }
}
