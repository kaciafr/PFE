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
        private float maxWakeUpTime = GameMetrix.WakeUpTime;
        private bool isWakingUp;
        private readonly AnimWait anim = new AnimWait();

        public void EnterState(HumainBrain humainBrain)
        {
            humainBrain.Agent.enabled = false;
            humainBrain.Animator.SetTrigger("KO");
            wakeUpTime = 0f;
            isWakingUp = false;
        }

        public void UpdateState(HumainBrain humainBrain)
        {
            if (!isWakingUp)
            {
                wakeUpTime += Time.deltaTime;
                if (wakeUpTime > maxWakeUpTime)
                {
                    isWakingUp = true;
                    anim.Begin(humainBrain.Animator, WakeUpHash, WakeUpTimeout);
                }
                return;
            }

            // Tant que l'animation WakeUp n'est pas finie, on reste dans KoState
            if (!anim.Tick(Time.deltaTime))
                return;

            isWakingUp = false;
            humainBrain.PnjGoTo(new SearchState(humainBrain, humainBrain.transform.position));
        }

        public void ExitState(HumainBrain humainBrain)
        {
            if (isWakingUp && humainBrain.Animator != null)
            {
                anim.Cancel(WakeUpHash);
                isWakingUp = false;
            }

            humainBrain.Agent.enabled = true;
        }
    }
}