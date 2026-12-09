using UnityEngine;

namespace Goblfin.TrapSystem
{
    [RequireComponent(typeof(Rigidbody))]
    public class BreakOnImpact : MonoBehaviour
    {
        [SerializeField] private GameObject spawnPrefab;
        [SerializeField] private float breakSpeed = 4f;
        [SerializeField] private bool snapToGround = true;

        [SerializeField] private float armDelay = 0.2f;

        private bool broken;
        private Rigidbody body;
        private float releasedAt;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            if (body.isKinematic) releasedAt = Time.time;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (broken || Time.time - releasedAt < armDelay) return;
            if (collision.relativeVelocity.magnitude < breakSpeed) return;
            broken = true;

            Vector3 position = transform.position;
            if (snapToGround && Physics.Raycast(position, Vector3.down, out RaycastHit hit, 5f, ~0, QueryTriggerInteraction.Ignore))
                position = hit.point;

            if (spawnPrefab != null)
                Instantiate(spawnPrefab, position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
