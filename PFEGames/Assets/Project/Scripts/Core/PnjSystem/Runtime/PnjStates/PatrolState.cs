using Goblfin.PnjSystem.Logic;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class PatrolState : IPnjStates
    {
       public StatePriority Priority => StatePriority.NullPriority;
       public float AgentSpeed { get; set; }
       private int currentStep;
       private float retryAt;

       private readonly BrainPnj guard;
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
          AgentSpeed = brainPnj.Data.GuardPatrolSpeed;
          isWaiting = false;
          GoToCurrentPoint();
       }

       public void UpdateState(BrainPnj brainPnj)
       {
          if (!guard.Move.Ready) return;
          if (currentPoint == null)
          {
             guard.Animation.CancelWait();
             if (Time.time >= retryAt) GoToCurrentPoint();
             return;
          }
          if (!isWaiting)
          {
             if (guard.Move.PathFailed)
             {
                currentPoint = null;
                currentStep++;
                retryAt = Time.time + 0.5f;
                guard.Move.ClearPath();
                return;
             }
             if (guard.Move.HasArrived)
             {
                isWaiting = true;
                StartWait(brainPnj, currentPoint);
             }
             return;
          }
          
          guard.Move.TurnTo(currentPoint.TargetRotation);
          
          waitTimer -= Time.deltaTime;

          if (guard.Animation.IsWaiting && guard.Animation.Tick(Time.deltaTime))
          {
             finished = true;
             currentPoint.Finish(brainPnj);
          }

          if (waitTimer > 0f || guard.Animation.IsWaiting) return;

          if (!finished) currentPoint.Finish(brainPnj);
          LeavePoint();
       }

       public void ExitState(BrainPnj brainPnj)
       {
          guard.Animation.CancelWait();

          isWaiting = false;
       }
       
       private void StartWait(BrainPnj humainBrain, PointTime point)
       {
          currentPoint = point;
          waitTimer = point.MinTime;
          finished = false;

          humainBrain.Animation.BeginRoutine(point.AnimationName, point.AnimDuration);
       }

       private void LeavePoint()
       {
          isWaiting = false;
          currentStep++;
          GoToCurrentPoint();
       }

       private void GoToCurrentPoint()
       {
          currentPoint = null;
          isWaiting = false;
          retryAt = Time.time + 0.5f;
          if (!guard.Move.Ready) return;

          var points = guard.RoutinePattern;
          for (int i = 0; points != null && i < points.Count; i++, currentStep++)
          {
             currentStep %= points.Count;
             var point = points[currentStep];
             if (point == null || !guard.Move.MoveTo(point.transform.position)) continue;
             currentPoint = point;
             return;
          }
          guard.Move.ClearPath();
       }
    }
}