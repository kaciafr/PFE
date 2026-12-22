using System;
using System.Collections.Generic;
using UnityEngine;
using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Runtime;

namespace Goblfin.PnjSystem
{
    public static class AlertManager
    {
        public static AlertStates CurrentAlertState { get; private set; }
        
        private static readonly HashSet<BrainPnj> chasing = new();
        private static readonly HashSet<BrainPnj> searching = new();
        
        public static int ChasingCount => chasing.Count;
        public static int SearchingCount => searching.Count;
        
        public static event Action<AlertStates> OnAlertStateChange;

        public static void OnStateChanged(BrainPnj guard, IPnjStates previous, IPnjStates current)
        {
            if (!guard.isActiveAndEnabled) return;
            SetAlert(guard, current switch
            {
                ChaseState or ThrowState => AlertStates.Chasing,
                SearchState => AlertStates.Searching,
                _ => AlertStates.Calm
            });
        }

        public static void SetAlert(BrainPnj brainPnj, AlertStates state)
        {
            chasing.Remove(brainPnj);
            searching.Remove(brainPnj);

            switch (state)
            {
                case AlertStates.Chasing:
                    chasing.Add(brainPnj);
                    break;
                case AlertStates.Searching:
                    searching.Add(brainPnj);
                    break;
            }

            UpdateAlertLevel();
        }

        public static void UnRegisterAlert(BrainPnj brainPnj)
        {
            chasing.Remove(brainPnj);
            searching.Remove(brainPnj);
            UpdateAlertLevel();
        }

        private static void UpdateAlertLevel()
        {
            AlertStates nextAlert = AlertRules.GlobalLevel(ChasingCount, SearchingCount);

            if (CurrentAlertState == nextAlert) return;

            CurrentAlertState = nextAlert;
            OnAlertStateChange?.Invoke(CurrentAlertState);
        }

        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            chasing.Clear();
            searching.Clear();

            CurrentAlertState = AlertStates.Calm;
            OnAlertStateChange = null;
        }
    }
}