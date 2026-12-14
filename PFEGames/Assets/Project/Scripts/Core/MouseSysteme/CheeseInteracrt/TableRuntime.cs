using System.Collections.Generic;
using Goblfin.PnjSystem;
using Runtime.Project.Scripts.Core;
using UnityEngine;

namespace Goblfin.CheeseInteracrt
{
    public class TableRuntime : MonoBehaviour
    {
        [SerializeField] private TableData settings;
        [SerializeField] private List<BrainPnj> pnjSit = new();
        [SerializeField] private RatTelekinesie ratTelekinesi = new();
        [SerializeField] private ElementSimulation elementSimulation;

        private TableLogic logic;
        private bool tableBurnNotified;

        private void Awake()
        {
            logic = new TableLogic(settings, pnjSit, ratTelekinesi);
            
           
        }

        private void OnEnable()
        {
            logic.OnEnable();
        }

        private void OnDisable()
        {
            logic.OnDisable();
        }

        private void LateUpdate()
        {
            bool isBurning = elementSimulation != null && elementSimulation.CurrentState is HotState;

            if (isBurning && !tableBurnNotified)
            {
                tableBurnNotified = true;
                logic.TriggerScare();
            }
            else if (!isBurning)
            {
                tableBurnNotified = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (logic == null) return;

            if (other.CompareTag("Cheese"))
            {
                logic.RegisterCheese(other.transform);
                return;
            }
            
            if (other.TryGetComponent<RatBrain>(out _))
            {
                logic.TriggerScare();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == settings.CheeseLayer)
            {
                return;
            }
        }
        
    }
}