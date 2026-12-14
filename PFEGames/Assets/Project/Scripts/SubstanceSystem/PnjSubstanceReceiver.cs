using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin.TrapSystem
{
    [RequireComponent(typeof(BrainPnj))]
    public class PnjSubstanceReceiver : MonoBehaviour, ISlippable, IBlindable
    {
        private BrainPnj brain;
        private int blindVersion;

        public bool IsBlind { get; private set; }

        private void Awake() => brain = GetComponent<BrainPnj>();

        public void Slip(Vector3 direction)
        {
            if (brain.PnjStates is KoState) return;
            brain.ForceState(new KoState());
        }

        public async void Blind(float duration)
        {
            int version = ++blindVersion;
            IsBlind = true;
            brain.Vision.VisionNerf();

            try
            {
                await Awaitable.WaitForSecondsAsync(duration, destroyCancellationToken);
            }
            catch (System.OperationCanceledException)
            {
                return;
            }

            if (version != blindVersion) return;

            IsBlind = false;
            brain.Vision.VisionNormal();
        }

        [ContextMenu("Test Slip")]
        private void TestSlip() => Slip(transform.forward);

        [ContextMenu("Test Blind 10s")]
        private void TestBlind() => Blind(10f);
    }
}
