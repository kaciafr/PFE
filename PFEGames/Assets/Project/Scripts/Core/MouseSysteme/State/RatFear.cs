using UnityEngine;
using UnityEngine.AI;

namespace Goblfin
{
    public class RatFear : IRatState
    {
        private readonly Transform fireFear;

        // Réglages
        private const float FleeDistance = 12f;      // distance visée devant le rat
        private const float AngleStep = 30f;         // pas entre les directions testées
        private const int AngleSteps = 6;            // 6 de chaque côté => jusqu'à ±180°
        private const float MinDestinationDelta = 0.75f; // évite de relancer le path pour rien

        public float TargetSpeed => 6f;

        public RatFear(Transform fearTarget)
        {
            fireFear = fearTarget;
        }

        public void EnterState(RatBrain rat) => Flee(rat);

        public void Update(RatBrain rat)
        {
            Flee(rat);
        }

        public void Exit(RatBrain rat)
        {
            if (rat.Agent.enabled && rat.Agent.isOnNavMesh)
                rat.Agent.ResetPath();
        }

        private void Flee(RatBrain rat)
        {
            if (fireFear == null || !rat.Agent.enabled || !rat.Agent.isOnNavMesh) return;

            Vector3 ratPos = rat.transform.position;
            Vector3 away = ratPos - fireFear.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = rat.transform.forward;
            away.Normalize();

            Vector3 bestPoint = ratPos;
            float bestScore = float.MinValue;

            for (int i = 0; i <= AngleSteps; i++)
            {
                for (int side = 0; side < (i == 0 ? 1 : 2); side++)
                {
                    float angle = i * AngleStep * (side == 0 ? 1f : -1f);
                    Vector3 dir = Quaternion.Euler(0f, angle, 0f) * away;
                    Vector3 target = ratPos + dir * FleeDistance;

                    Vector3 reach = NavMesh.Raycast(ratPos, target, out NavMeshHit hit, NavMesh.AllAreas)
                        ? hit.position
                        : target;

                    if (!NavMesh.SamplePosition(reach, out NavMeshHit valid, 2f, NavMesh.AllAreas))
                        continue;

                    float score = Vector3.Distance(valid.position, fireFear.position) - i * 0.5f;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestPoint = valid.position;
                    }
                }
            }

            if ((bestPoint - rat.Agent.destination).sqrMagnitude > MinDestinationDelta * MinDestinationDelta)
                rat.Agent.SetDestination(bestPoint);
        }
    }
}