using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class ResolveState : IPnjStates
    {
       private enum Phase { GoToSource, GoToProblem }

       public StatePriority Priority => StatePriority.Resolve;
       public float AgentSpeed { get; set; }

       private readonly ElementSimulation elementSim;
       private readonly ResolutionSource resolutionSource;
       private GrabThings grabThings;
       private ResolveProblem resolveProblem;
       private Phase phase;
       private float arrivedTimer;

       public ResolveState(ElementSimulation elementSim, ResolutionSource resolutionSource)
       {
          this.elementSim = elementSim;
          this.resolutionSource = resolutionSource;
       }

       public void EnterState(BrainPnj brainPnj)
       {
          AgentSpeed = brainPnj.data.GuardChaseSpeed;
          
          grabThings = brainPnj.GetAptitude<GrabThings>();
          resolveProblem = brainPnj.GetAptitude<ResolveProblem>();

          brainPnj.Agent.isStopped = false;
          brainPnj.Agent.SetDestination(resolutionSource.transform.position);
          phase = Phase.GoToSource;
          arrivedTimer = 0f;
       }

       public void UpdateState(BrainPnj brainPnj)
       {
          if (resolveProblem == null || elementSim == null || resolutionSource == null
              || !elementSim.IsOnFire)
          {
             brainPnj.PnjGoTo(new PatrolState(brainPnj));
             return;
          }

          if (brainPnj.Agent.remainingDistance <= brainPnj.Agent.stoppingDistance + 0.5f)
          {
             switch (phase)
             {
                case Phase.GoToSource:
                   if (grabThings.Grab(resolutionSource.gameObject))
                   {
                      phase = Phase.GoToProblem;
                      brainPnj.Agent.SetDestination(elementSim.transform.position);
                   }
                   else if (Arrived(brainPnj))
                   {
                      arrivedTimer += Time.deltaTime;
                      if (arrivedTimer > 1f)
                      {
                         brainPnj.PnjGoTo(new SearchState(brainPnj, brainPnj.transform.position));
                      }
                   }
                   break;

                case Phase.GoToProblem:
                   if (resolveProblem.CloseToTheProbleme(elementSim))
                      
                   {
                      brainPnj.Agent.speed = 0;
                      resolveProblem.Resolve(elementSim);
                   }

                   break;
             }
          }
       }

       public void ExitState(BrainPnj brainPnj)
       {
          grabThings?.UnGrab();
          brainPnj.Agent.isStopped = false;
          Communication.EndAction(brainPnj);
       }

       private static bool Arrived(BrainPnj brainPnj) =>
          !brainPnj.Agent.pathPending && brainPnj.Agent.remainingDistance <= brainPnj.Agent.stoppingDistance + 0.5f;
    }
}