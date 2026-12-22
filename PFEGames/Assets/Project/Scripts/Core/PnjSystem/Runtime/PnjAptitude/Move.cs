using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
    public abstract class Move : PnjAptitude
    {
        public abstract bool Ready { get; }
        public abstract bool IsStopped { get; }
        public abstract float StoppingDistance { get; }
        public abstract bool PathFailed { get; }
        public abstract bool Arrived(float tolerance = 0.1f);
        public bool HasArrived => Arrived();

        public abstract bool MoveTo(Vector3 destination);
        public abstract void Track(Vector3 destination);
        public abstract bool CanReach(Vector3 destination);
        public abstract void Stop();
        public abstract void ClearPath();
        public abstract void SetNavigationEnabled(bool enabled);
        public abstract void SetTargetSpeed(float speed);
        public abstract void SetAutoRotation(bool enabled);

        public void TurnTo(Quaternion rotation, float rate = 5f)
            => transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * rate);

        public void Face(Vector3 position, float rate = 5f)
        {
            Vector3 direction = position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.001f) return;
            Quaternion rotation = Quaternion.LookRotation(direction);
            if (rate <= 0f) transform.rotation = rotation;
            else TurnTo(rotation, rate);
        }
    }
}
