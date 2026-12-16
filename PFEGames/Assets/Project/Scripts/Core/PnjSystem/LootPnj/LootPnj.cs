using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin
{
    public class LootPnj : MonoBehaviour
    {

        private BrainPnj brainPnj;
        private GameObject spawned;
        [SerializeField] private GameObject lootPrefab;
        [SerializeField] private GameObject equipementDespauwn;
        private bool looted; 

        private void Awake()
        {
            brainPnj = GetComponent<BrainPnj>();
        }
        
        void Update()
        {
            if (brainPnj.PnjStates is not KoState || looted) return;
            looted = true;
            spawned = Instantiate(lootPrefab, transform.position, Quaternion.identity);
            equipementDespauwn.SetActive(true);
            
        }
    }
}
