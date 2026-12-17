using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class KoState : IPnjStates
    {
        private static readonly int WakeUpHash = Animator.StringToHash("WakeUp");
        private const float WakeUpTimeout = 5f; // Sécurité anti-blocage si la transition est absente

        public StatePriority Priority => StatePriority.KaijuPriority;
        public float AgentSpeed => 0;

        private float wakeUpTime;
        private float maxWakeUpTime;
        private bool isWakingUp;
        private readonly AnimWait anim = new AnimWait();

        public void EnterState(BrainPnj brainPnj)
        {
            maxWakeUpTime = brainPnj.data.WakeUpTime;
            brainPnj.Agent.enabled = false;
            brainPnj.Animator.SetTrigger("KO");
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
                    anim.Begin(brainPnj.Animator, WakeUpHash, WakeUpTimeout);
                }
                return;
            }

            // Tant que l'animation WakeUp n'est pas finie, on reste dans KoState
            if (!anim.Tick(Time.deltaTime))
                return;

            isWakingUp = false;
            brainPnj.PnjGoTo(new SearchState(brainPnj, brainPnj.transform.position));
        }

        public void ExitState(BrainPnj brainPnj)
        {
            if (isWakingUp && brainPnj.Animator != null)
            {
                anim.Cancel(WakeUpHash);
                isWakingUp = false;
            }

            brainPnj.Agent.enabled = true;
        }
    }
}