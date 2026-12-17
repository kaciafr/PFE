using UnityEngine;
using UnityEngine.Pool;

public class VFXReturnToPool : MonoBehaviour
{
    public ParticleSystem vfx;
    internal ObjectPool<ParticleSystem> pool;

    private void OnParticleSystemStopped()
    {
        pool.Release(vfx);
    }
}