using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Goblfin.PnjSystem.FeedBack
{
    public enum AlertStates
    {
        Calm,
        Chasing,
        Searching,
    }
    public static class AlertManager
    {
        public static AlertStates CurrentAlertState { get; private set; }
        
        private static List<BrainPnj> chasing = new List<BrainPnj>();
        private static List<BrainPnj> searching = new List<BrainPnj>();
        
        public static int ChasingCount => chasing.Count;
        public static int SearchingCount => searching.Count;
        
        public static event Action<AlertStates> OnAlertStateChange;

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
            AlertStates nextAlert =
                chasing.Count > 0 ? AlertStates.Chasing :
                searching.Count > 0 ? AlertStates.Searching :
                AlertStates.Calm;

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