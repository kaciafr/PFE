using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class PatrolState : IPnjStates
    {
       public StatePriority Priority => StatePriority.Patrol;
       public float AgentSpeed => GameMetrix.GuardPatrolSpeed;

       private readonly BrainPnj guard;
       private readonly AnimWait anim = new AnimWait();
       private PointTime currentPoint;
       private float waitTimer;
       private bool isWaiting;
       private bool finished;       // l'interaction du point a déjà été déclenchée par l'animation

       public PatrolState(BrainPnj brainPnj)
       {
          guard = brainPnj;
       }

       public void EnterState(BrainPnj brainPnj)
       {
          isWaiting = false;
          GoToCurrentPoint();
       }

       public void UpdateState(BrainPnj brainPnj)
       {
          if (guard.RoutinePattern.Count == 0) return;
          
          

          // en route vers le point
          if (!isWaiting)
          {
             if (!guard.Agent.pathPending && guard.Agent.remainingDistance <= guard.Agent.stoppingDistance + 0.1f)
             {
                isWaiting = true;
                StartWait(brainPnj, guard.RoutinePattern[guard.currentStep]);
             }
             return;
          }
          
          // arrêté : il se tourne dans la direction voulue par le point
          guard.transform.rotation = Quaternion.Slerp(
             guard.transform.rotation,
             currentPoint.TargetRotation,
             Time.deltaTime * 5f);
          
          waitTimer -= Time.deltaTime;

          if (anim.IsRunning && anim.Tick(Time.deltaTime))
          {
             finished = true;
             currentPoint.Finish(brainPnj);// la suite s'enchaîne à la fin de l'animation
          }

          // il repart quand le temps minimum ET l'animation sont terminés
          if (waitTimer > 0f || anim.IsRunning) return;

          if (!finished) currentPoint.Finish(brainPnj);   // point sans animation : interaction à la fin de l'attente
          LeavePoint();
       }

       public void ExitState(BrainPnj brainPnj)
       {
          // un garde interrompu n'enchaîne rien et ne laisse pas de trigger armé
          if (anim.IsRunning && currentPoint != null)
             anim.Cancel(currentPoint.TriggerHash);

          isWaiting = false;
       }

       private void StartWait(BrainPnj brain, PointTime point)
       {
          currentPoint = point;
          waitTimer = point.MinTime;
          finished = false;

          if (!point.HasAnimName) return;                 // pas d'animation : seul MinTime compte

          if (brain.Animator != null && AnimWait.HasTrigger(brain.Animator, point.TriggerHash))
             anim.Begin(brain.Animator, point.TriggerHash, point.AnimDuration + 2f);
          else
             anim.BeginDelay(point.AnimDuration);         // nom de trigger faux : durée de secours
       }

       private void LeavePoint()
       {
          isWaiting = false;
          guard.currentStep = (guard.currentStep + 1) % guard.RoutinePattern.Count;
          GoToCurrentPoint();
       }

       private void GoToCurrentPoint()
       {
          if (guard.RoutinePattern.Count == 0) return;
          guard.Agent.destination = guard.RoutinePattern[guard.currentStep].transform.position;
       }
    }
}