using System;
using System.Collections.Generic;
using Goblfin.Player.States;
using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin.CheeseInteracrt
{
    public class TableLogic
    {
        private readonly TableData settings;
        private readonly List<BrainPnj> pnjSit;
        private readonly RatTelekinesie  ratTelekinesie;
        
        public event Action<Transform> CheeseDetected;
        public event Action ScareTriggered;

        public TableLogic(TableData settings, List<BrainPnj> pnjSit, RatTelekinesie ratTelekinesie)
        {
            this.settings = settings;
            this.ratTelekinesie = ratTelekinesie;
            this.pnjSit = pnjSit ?? new List<BrainPnj>();
        }
        
        public void OnEnable()
        {
            
            CheeseDetected += HandleCheeseDetected;
            ScareTriggered += HandleScareTriggered;
        }

        public void OnDisable()
        {
            CheeseDetected -= HandleCheeseDetected;
            ScareTriggered -= HandleScareTriggered;
        }

        public void RegisterCheese(Transform cheeseTransform)
        {
            if (cheeseTransform == null) return;
            CheeseDetected?.Invoke(cheeseTransform);
        }

        public void TriggerScare()
        {
            ScareTriggered?.Invoke();
        }
        
        private void HandleCheeseDetected(Transform cheeseTransform)
        {
            foreach (var rat in ratTelekinesie.Brains)
            {
                rat.RatGoTo(new CheeseState(cheeseTransform));
            }
            Debug.Log($"Cheese detected on table: {cheeseTransform.name}");
        }

        private void HandleScareTriggered()
        {
            Debug.Log("Bouuuuuu");
            foreach (var pnj in pnjSit)
            {
                pnj.ForceState(new ScareState(pnj));
            }
        }
        
    }
}