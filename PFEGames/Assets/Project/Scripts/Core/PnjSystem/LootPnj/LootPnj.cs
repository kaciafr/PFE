using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin
{
    public class LootPnj : MonoBehaviour
    {

        private HumainBrain humainBrain;
        private GameObject spawned;
        [SerializeField] private GameObject lootPrefab;
        [SerializeField] private GameObject equipementDespauwn;
        private bool looted; 

        private void Awake()
        {
            humainBrain = GetComponent<HumainBrain>();
        }
        
        void Update()
        {
            if (humainBrain.PnjStates is not KoState || looted) return;
            looted = true;
            spawned = Instantiate(lootPrefab, transform.position, Quaternion.identity);
            equipementDespauwn.SetActive(true);
            
        }
    }
}
