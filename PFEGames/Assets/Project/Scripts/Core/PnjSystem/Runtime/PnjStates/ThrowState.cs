using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Runtime;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class ThrowState : IPnjStates
    {
        public StatePriority Priority => StatePriority.Chase;
        public float AgentSpeed => 0;
        
        private const float ThrowInterval = 2.5f;
        private const float LostSightGrace = 5f;  

        private readonly IDetected target;
        private ThrowThingsManager thrower;
        private VisionCone vision;
        private float nextReachCheck;
        private float nextThrowTime;
        private float lostSightTimer;
        
        public ThrowState(IDetected target)
        {
            this.target = target;
        }
        
        public void EnterState(BrainPnj brainPnj)
        {
            Debug.Log("Throw State");
            thrower = brainPnj.GetAptitude<ThrowThingsManager>();
            vision = brainPnj.Vision;

            brainPnj.Move.ClearPath();
            brainPnj.Move.SetAutoRotation(false);

            nextReachCheck = Time.time + 0.5f;
            nextThrowTime = Time.time;                    
            lostSightTimer = 0f;
        }

        public void UpdateState(BrainPnj brainPnj)
        {
            if (target is not Component component || !component || thrower == null || vision == null)
            {
                brainPnj.PnjGoTo(new SearchState(brainPnj, brainPnj.transform.position));
                return;
            }
            Vector3 targetPos = target.transform.position;

            if (!vision.CanSee(target))
            {
                lostSightTimer += Time.deltaTime;
                if (lostSightTimer > LostSightGrace)
                {
                    brainPnj.PnjGoTo(new SearchState(brainPnj, targetPos)); 
                    return;
                }
            }
            else
            {
                lostSightTimer = 0f;
            }
            
            if (thrower.RocksLeft == 0 && Time.time >= nextThrowTime)
            {
                brainPnj.PnjGoTo(new SearchState(brainPnj, brainPnj.transform.position));
                return;
            }
            
            if (!thrower.InRange(targetPos, 1.2f))
            {
                brainPnj.PnjGoTo(new ChaseState(target));
                return;
            }

            if (Time.time >= nextReachCheck)
            {
                nextReachCheck = Time.time + 0.5f;
                if (brainPnj.Move.CanReach(targetPos))
                {
                    brainPnj.PnjGoTo(new ChaseState(target));
                    return;
                }
            }

            brainPnj.Move.Face(targetPos, 8f);
            
            if (Time.time >= nextThrowTime && thrower.RocksLeft > 0)
            {
                nextThrowTime = Time.time + ThrowInterval;
                thrower.SetTarget(targetPos);
                brainPnj.Animation.BeginThrow();
            }
        }

        public void ExitState(BrainPnj brainPnj)
        {
            brainPnj.Animation.CancelThrow();
            brainPnj.Move.SetAutoRotation(true);
        }
    }
}