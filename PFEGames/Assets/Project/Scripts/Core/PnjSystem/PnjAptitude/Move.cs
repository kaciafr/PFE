using UnityEngine;

namespace Goblfin.PnjSystem
{
    public abstract class Move : PnjAptitude
    {
        public abstract void MoveTo(Vector3 destination);
        public abstract void Stop();
        public abstract void SetTargetSpeed(float speed);
        public abstract bool HasArrived {get;}
    }
}