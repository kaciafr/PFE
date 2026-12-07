using UnityEngine;

namespace Goblfin
{
    public class PatrolState : IMouseState
    {

        public void Enter(MouseGroupe groupe)
        {
            MouseAgent[] agents = groupe.Agents;
            if (agents == null) return;

            for (int i = 0; i < agents.Length; i++)
            {
                ref MouseAgent agent = ref agents[i];

                agent.waitTimer = Random.Range(0f, groupe.MaxWait);

                if (agent.targetMousePoint == null && agent.currentMousePoint != null)
                    agent.targetMousePoint = groupe.NextPoint(agent.currentMousePoint);
            }
        }

        public void Update(MouseGroupe groupe, float dt)
        {
            MouseAgent[] agents = groupe.Agents;
            if (agents == null) return;

            for (int i = 0; i < agents.Length; i++)
            {
                ref MouseAgent agent = ref agents[i];

                if (agent.mouseTransform == null || agent.targetMousePoint == null) continue;

                if (agent.waitTimer > 0f)
                {
                    agent.waitTimer -= dt;
                    continue;
                }

                if (!MoveTowardsTarget(ref agent, groupe, dt)) continue;

                agent.currentMousePoint = agent.targetMousePoint;
                agent.targetMousePoint = groupe.NextPoint(agent.currentMousePoint);
                agent.waitTimer = Random.Range(groupe.MinWait, groupe.MaxWait);
            }
        }

        public void Exit(MouseGroupe groupe)
        {
        }

        private static bool MoveTowardsTarget(ref MouseAgent agent, MouseGroupe groupe, float dt)
        {
            Vector3 targetPos = agent.targetMousePoint.Position;
            Vector3 newPos = Vector3.MoveTowards(agent.mouseTransform.position, targetPos, agent.speed * dt);
            agent.mouseTransform.position = newPos;

            Vector3 dir = targetPos - newPos;
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.0001f)
            {
                Quaternion look = Quaternion.LookRotation(dir);
                agent.mouseTransform.rotation =
                    Quaternion.Slerp(agent.mouseTransform.rotation, look, groupe.turnSpeed * dt);
            }

            return (targetPos - newPos).sqrMagnitude <= groupe.ArriveSqr;
        }
    }
}