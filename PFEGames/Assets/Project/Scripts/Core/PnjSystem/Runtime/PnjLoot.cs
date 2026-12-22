using UnityEngine;

namespace Goblfin.PnjSystem
{
    internal sealed class PnjLoot
    {
        private readonly GameObject loot;
        private readonly GameObject equipment;
        private bool dropped;

        public PnjLoot(GameObject loot, GameObject equipment)
        {
            this.loot = loot;
            this.equipment = equipment;
        }

        public void OnStateChanged(BrainPnj guard, IPnjStates previous, IPnjStates current)
        {
            if (current is not KoState || dropped || loot == null) return;
            dropped = true;
            Vector3 position = guard.transform.position;

            // Une même référence de scène représente l'objet déjà porté.
            if (loot == equipment && loot.scene.IsValid())
            {
                loot.transform.SetParent(null);
                loot.transform.position = position;
                loot.SetActive(true);
                return;
            }

            Object.Instantiate(loot, position, Quaternion.identity).SetActive(true);
            if (equipment != null) equipment.SetActive(true);
        }
    }
}
