using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class ResolveState : IPnjStates
    {
       private enum Phase { GoToSource, GoToProblem }

       public StatePriority Priority => StatePriority.Resolve;
       public float AgentSpeed => GameMetrix.GuardChaseSpeed;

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

       public void EnterState(HumainBrain humainBrain)
       {
          grabThings = humainBrain.GetAptitude<GrabThings>();
          resolveProblem = humainBrain.GetAptitude<ResolveProblem>();

          humainBrain.Agent.isStopped = false;
          humainBrain.Agent.SetDestination(resolutionSource.transform.position);
          phase = Phase.GoToSource;
          arrivedTimer = 0f;
       }

       public void UpdateState(HumainBrain humainBrain)
       {
          if (resolveProblem == null || elementSim == null || resolutionSource == null
              || !elementSim.IsOnFire)
          {
             humainBrain.PnjGoTo(new PatrolState(humainBrain));
             return;
          }

          if (humainBrain.Agent.remainingDistance <= humainBrain.Agent.stoppingDistance + 0.5f)
          {
             switch (phase)
             {
                case Phase.GoToSource:
                   if (grabThings.Grab(resolutionSource.gameObject))
                   {
                      phase = Phase.GoToProblem;
                      humainBrain.Agent.SetDestination(elementSim.transform.position);
                   }
                   else if (Arrived(humainBrain))
                   {
                      arrivedTimer += Time.deltaTime;
                      if (arrivedTimer > 1f)
                      {
                         humainBrain.PnjGoTo(new SearchState(humainBrain, humainBrain.transform.position));
                      }
                   }
                   break;

                case Phase.GoToProblem:
                   if (resolveProblem.CloseToTheProbleme(elementSim))
                   {
                      humainBrain.Agent.speed = 0;
                      resolveProblem.Resolve(elementSim);
                   }

                   break;
             }
          }
       }

       public void ExitState(HumainBrain humainBrain)
       {
          grabThings?.UnGrab();
          humainBrain.Agent.isStopped = false;
          Communication.EndAction(humainBrain);
       }

       private static bool Arrived(HumainBrain humainBrain) =>
          !humainBrain.Agent.pathPending && humainBrain.Agent.remainingDistance <= humainBrain.Agent.stoppingDistance + 0.5f;
    }
}