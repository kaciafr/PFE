using Goblfin.Player;
using UnityEngine;

namespace Goblfin
{
    public class AttackState : IMouseState
    {
        private PlayerManager target;
        private MouseAgent[] agents;
        
        private const int MinMiceToKill = 3;
        private readonly float arriveSqr = 0.15f * 0.15f;
        private bool playerKilled;

        public AttackState(PlayerManager playerManager)
        {
            target = playerManager;
        }

        public void Enter(MouseGroupe groupe)
        {
            agents = groupe.Agents;
            playerKilled = false;
        }

        public void Update(MouseGroupe groupe, float dt)
        {
            int arrivedCount = 0;
            for (int i = 0; i < agents.Length; i++)
            {
                agents[i].mouseTransform.position = Vector3.MoveTowards(agents[i].mouseTransform.position, target.transform.position, dt);
                agents[i].mouseTransform.LookAt(target.transform);
                
                if ((agents[i].mouseTransform.position - target.transform.position).sqrMagnitude <= arriveSqr)
                    arrivedCount++;
                
                if (!playerKilled && arrivedCount >= MinMiceToKill)
                {
                    playerKilled = true;
                    target.Die();
                }
            }
        }

        public void Exit(MouseGroupe groupe)
        {
        }
    }
}