using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class KoState : IPnjStates
    {
        public StatePriority Priority => StatePriority.KaijuPriority;
        public float AgentSpeed => 0;

        private float wakeUpTime;
        private float maxWakeUpTime;
        private bool isWakingUp;

        public void EnterState(BrainPnj brainPnj)
        {
            maxWakeUpTime = brainPnj.Data.WakeUpTime;
            brainPnj.Move.SetNavigationEnabled(false);
            brainPnj.Animation.KnockOut();
            wakeUpTime = 0f;
            isWakingUp = false;
        }

        public void UpdateState(BrainPnj brainPnj)
        {
            if (!isWakingUp)
            {
                wakeUpTime += Time.deltaTime;
                if (wakeUpTime > maxWakeUpTime)
                {
                    isWakingUp = true;
                    brainPnj.Animation.BeginWakeUp();
                }
                return;
            }

            // Tant que l'animation WakeUp n'est pas finie, on reste dans KoState
            if (!brainPnj.Animation.Tick(Time.deltaTime))
                return;

            isWakingUp = false;
            brainPnj.PnjGoTo(new SearchState(brainPnj, brainPnj.transform.position));
        }

        public void ExitState(BrainPnj brainPnj)
        {
            if (isWakingUp)
            {
                brainPnj.Animation.CancelWait();
                isWakingUp = false;
            }

            brainPnj.Move.SetNavigationEnabled(true);
        }
    }
}