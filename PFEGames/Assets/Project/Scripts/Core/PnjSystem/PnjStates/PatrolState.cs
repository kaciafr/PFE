using Goblfin.PnjSystem.FeedBack;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class PatrolState : IPnjStates
    {
       public StatePriority Priority => StatePriority.NullPriority;
       public float AgentSpeed { get; set; }
       private int currentStep;

       private readonly BrainPnj guard;
       private readonly AnimWait anim = new AnimWait();
       private PointTime currentPoint;
       private float waitTimer;
       private bool isWaiting;
       private bool finished;
       public PatrolState(BrainPnj brainPnj)
       {
          guard = brainPnj;
       }
       public void EnterState(BrainPnj brainPnj)
       {
          AlertManager.SetAlert(brainPnj, AlertStates.Calm);
          AgentSpeed = brainPnj.Data.GuardPatrolSpeed;
          isWaiting = false;
          GoToCurrentPoint();
       }

       public void UpdateState(BrainPnj brainPnj)
       {
          if (guard.RoutinePattern.Count == 0) return;
          if (!isWaiting)
          {
             if (!guard.Agent.pathPending && guard.Agent.remainingDistance <= guard.Agent.stoppingDistance + 0.1f)
             {
                isWaiting = true;
                StartWait(brainPnj, guard.RoutinePattern[currentStep]);
             }
             return;
          }
          
          guard.transform.rotation = Quaternion.Slerp(
             guard.transform.rotation,
             currentPoint.TargetRotation,
             Time.deltaTime * 5f);
          
          waitTimer -= Time.deltaTime;

          if (anim.IsRunning && anim.Tick(Time.deltaTime))
          {
             finished = true;
             currentPoint.Finish(brainPnj);
          }

          if (waitTimer > 0f || anim.IsRunning) return;

          if (!finished) currentPoint.Finish(brainPnj);
          LeavePoint();
       }

       public void ExitState(BrainPnj brainPnj)
       {
          if (anim.IsRunning && currentPoint != null)
             anim.Cancel(currentPoint.TriggerHash);

          isWaiting = false;
       }
       
       private void StartWait(BrainPnj humainBrain, PointTime point)
       {
          currentPoint = point;
          waitTimer = point.MinTime;
          finished = false;

          if (!point.HasAnimName) return;

          if (humainBrain.Animator != null && AnimWait.HasTrigger(humainBrain.Animator, point.TriggerHash))
             anim.Begin(humainBrain.Animator, point.TriggerHash, point.AnimDuration + 2f);
          else
             anim.BeginDelay(point.AnimDuration);
       }

       private void LeavePoint()
       {
          isWaiting = false;
          currentStep = (currentStep + 1) % guard.RoutinePattern.Count;
          GoToCurrentPoint();
       }

       private void GoToCurrentPoint()
       {
          if (guard.RoutinePattern.Count == 0) return;
          guard.Agent.destination = guard.RoutinePattern[currentStep].transform.position;
       }
    }
}