using Unity.VisualScripting;
using UnityEngine;

namespace Goblfin.TrapSystem
{
    public class FlourCloud : MonoBehaviour
    {
        [SerializeField] private float radius = 66f; 
        [SerializeField] private float blindDuration = 4f ;
        [SerializeField] private float lifeTime = 5f ;

        public void Start()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            foreach (Collider hit in hits)
            {
                if (hit.GetComponentInParent<IBlindable>() is { } target)
                    target.Blind(blindDuration);
            }

            Destroy(gameObject, lifeTime);        
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}