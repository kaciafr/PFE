using System;
using Goblfin.CharactersSystem.Player.Interface;
using Goblfin.Player;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    
    public class InteractPoint : OverlapTrigger<HumainBrain>, IInteractable
    {
        [Header("Point Stop")]
        
        [Header("bool")]
        [SerializeField] private bool playerCanInteract;
        [field: SerializeField] public bool ItBoycott { get; set; }
        
        [Header("AnimInfo")]
        [SerializeField] private string animTriggerName;

        private HumainBrain pnj;
        [SerializeField] private KillZone killZone;
        public event Action IsBoycotted;
        

        public bool CanInteract => playerCanInteract;
        

        private void OnEnable()
        {
            killZone.OnDeath += Boycott;
        }

        private void OnDisable()
        {
            killZone.OnDeath -= Boycott;
        }

        private void Boycott()
        {
            ItBoycott = true;
            IsBoycotted?.Invoke();
        }

        protected override void OnZoneEnter(HumainBrain target)
        {
            base.OnZoneEnter(target);
            
            pnj = target;
        }

        protected override void OnZoneExit(HumainBrain target)
        {
            pnj = null;
        }

        public void Interact(HumainBrain target)
        {
            pnj = target;
            Debug.Log(pnj);
            Interact();
        }

        public void Interact()
        {
            if(!ItBoycott) return;
            pnj.PnjGoTo(new KoState());
        }
    }
}
