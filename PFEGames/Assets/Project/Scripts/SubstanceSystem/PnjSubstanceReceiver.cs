using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin.TrapSystem
{
    [RequireComponent(typeof(HumainBrain))]
    public class PnjSubstanceReceiver : MonoBehaviour, ISlippable, IBlindable
    {
        private HumainBrain humainBrain;
        private int blindVersion;

        public bool IsBlind { get; private set; }

        private void Awake() => humainBrain = GetComponent<HumainBrain>();

        public void Slip(Vector3 direction)
        {
            if (humainBrain.PnjStates is KoState) return;
            humainBrain.ForceState(new KoState());
        }

        public async void Blind(float duration)
        {
            int version = ++blindVersion;
            IsBlind = true;
            humainBrain.Vision.VisionNerf();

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
            humainBrain.Vision.VisionNormal();
        }

        [ContextMenu("Test Slip")]
        private void TestSlip() => Slip(transform.forward);

        [ContextMenu("Test Blind 10s")]
        private void TestBlind() => Blind(10f);
    }
}
