using UnityEngine;

namespace Goblfin.PnjSystem.Visuel
{
    public sealed class PnjAnimation : IPnjAnimation
    {
        private static readonly int WakeUp = Animator.StringToHash("WakeUp");
        private static readonly int Throw = Animator.StringToHash("Throw");
        private readonly Animator animator;
        private readonly AnimWait wait = new AnimWait();
        private int pendingTrigger;

        public PnjAnimation(Animator animator) => this.animator = animator;
        public bool IsWaiting => wait.IsRunning;
        public bool Tick(float deltaTime) => wait.Tick(deltaTime);

        public void KnockOut() => animator.SetTrigger("KO");
        public void Kick() => animator.SetTrigger("Kicking");
        public void BeginThrow() => animator.SetTrigger(Throw);
        public void CancelThrow() => animator.ResetTrigger(Throw);

        public void BeginWakeUp()
        {
            pendingTrigger = WakeUp;
            wait.Begin(animator, WakeUp, 5f);
        }

        public void BeginRoutine(string trigger, float duration)
        {
            CancelWait();
            if (string.IsNullOrWhiteSpace(trigger)) return;
            pendingTrigger = Animator.StringToHash(trigger);
            if (animator != null && AnimWait.HasTrigger(animator, pendingTrigger))
                wait.Begin(animator, pendingTrigger, duration + 2f);
            else
                wait.BeginDelay(duration);
        }

        public void CancelWait()
        {
            if (wait.IsRunning) wait.Cancel(pendingTrigger);
        }
    }
}
