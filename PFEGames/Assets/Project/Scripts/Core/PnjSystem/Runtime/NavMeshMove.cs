using Goblfin.PnjSystem.Runtime;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin.PnjSystem
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NavMeshMove : Move
    {
        [SerializeField, Min(0.01f)] private float repathInterval = 0.15f;
        [SerializeField, Min(0f)] private float repathDistance = 0.25f;

        private NavMeshAgent agent;
        private NavMeshPath reachPath;
        private float targetSpeed;
        private Vector3 destination;
        private float nextRepath;
        private bool accepted;

        public override bool Ready => agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh;
        public override bool IsStopped => Ready && agent.isStopped;
        public override float StoppingDistance => agent.stoppingDistance;
        public override bool PathFailed => Ready && (!accepted || (!agent.pathPending &&
            (agent.pathStatus != NavMeshPathStatus.PathComplete ||
             (!agent.hasPath && float.IsInfinity(agent.remainingDistance)))));

        private void Awake() => agent = GetComponent<NavMeshAgent>();

        private void Update()
        {
            if (agent == null || !agent.enabled) return;
            float speed = agent.speed;
            if (speed == targetSpeed) return;
            agent.speed = Mathf.MoveTowards(speed, targetSpeed, (targetSpeed > speed ? 3f : 8f) * Time.deltaTime);
        }

        public override bool Arrived(float tolerance = 0.1f)
            => Ready && accepted && !agent.pathPending && agent.pathStatus == NavMeshPathStatus.PathComplete
               && agent.remainingDistance <= agent.stoppingDistance + tolerance;

        public override bool MoveTo(Vector3 position)
        {
            destination = position;
            nextRepath = Time.time + repathInterval;
            if (!Ready) return accepted = false;
            accepted = agent.SetDestination(position);
            if (!accepted) agent.ResetPath();
            agent.isStopped = !accepted;
            return accepted;
        }

        // Les entrées d'état appellent MoveTo immédiatement. Seul le suivi est cadencé.
        public override void Track(Vector3 position)
        {
            if (Time.time < nextRepath || !Ready || agent.pathPending) return;
            nextRepath = Time.time + repathInterval;
            if (!agent.isStopped && !PathFailed && (position - destination).sqrMagnitude < repathDistance * repathDistance
                && (agent.hasPath || Arrived())) return;
            MoveTo(position);
        }

        public override bool CanReach(Vector3 position)
        {
            if (!Ready || !NavMesh.SamplePosition(position, out var hit, 0.5f, agent.areaMask)) return false;
            reachPath ??= new NavMeshPath();
            return agent.CalculatePath(hit.position, reachPath) && reachPath.status == NavMeshPathStatus.PathComplete;
        }

        public override void Stop()
        {
            if (Ready && !agent.isStopped) agent.isStopped = true;
        }

        public override void ClearPath()
        {
            accepted = false;
            if (Ready) agent.ResetPath();
        }

        public override void SetNavigationEnabled(bool enabled)
        {
            accepted = false;
            if (agent != null) agent.enabled = enabled;
        }

        public override void SetAutoRotation(bool enabled)
        {
            if (agent != null) agent.updateRotation = enabled;
        }

        public override void SetTargetSpeed(float speed) => targetSpeed = speed;
    }
}
