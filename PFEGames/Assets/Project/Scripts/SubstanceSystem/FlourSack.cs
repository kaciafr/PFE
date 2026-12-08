using UnityEngine;

namespace Goblfin.TrapSystem
{
    public class FlourSack : MonoBehaviour
    {
        [SerializeField] private GameObject cloudPrefab;
        [SerializeField] private float breakSpeed;
        private bool broken;



        private void OnCollisionEnter(Collision collision)
        {
            if (broken || collision.relativeVelocity.magnitude < breakSpeed) return;
            broken = true;

            Instantiate(cloudPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}