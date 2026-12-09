using Goblfin.PnjSystem;
using UnityEngine;

namespace Goblfin.TrapSystem
{
    public class PnjSubstanceReceiver : MonoBehaviour, ISlippable, IBlindable
    {

        private BrainPnj brain;
        private int blindVersion; 

        public bool isBlind; 
        
        public void Slip(Vector3 direction)
        {
            if (brain.PnjStates is KoState) return; 
            brain.ForceState(new KoState());
        }

        public async  void Blind(float duration)
        {
            int version = ++blindVersion;
            isBlind = true;
            brain.Vision.VisionNerf();
            
            await Awaitable.WaitForSecondsAsync(duration, destroyCancellationToken);
            if (version != blindVersion) return;

            isBlind = false;
            brain.Vision.VisionNormal();
        }
    }
}