using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Runtime;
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
       private Phase phase;
       private float arrivedTimer;
       private float travelDeadline;

       public ResolveState(ElementSimulation elementSim, ResolutionSource resolutionSource)
       {
          this.elementSim = elementSim;
          this.resolutionSource = resolutionSource;
       }

       public void EnterState(BrainPnj brainPnj)
       {
          AgentSpeed = brainPnj.Data.GuardChaseSpeed;
          
          grabThings = brainPnj.GetAptitude<GrabThings>();

          travelDeadline = Time.time + brainPnj.Data.ResolutionTimeout;
          if (resolutionSource != null) brainPnj.Move.MoveTo(resolutionSource.transform.position);
          phase = Phase.GoToSource;
          arrivedTimer = 0f;
       }

       public void UpdateState(BrainPnj brainPnj)
       {
          if (elementSim == null || !elementSim.isActiveAndEnabled || resolutionSource == null
              || !resolutionSource.isActiveAndEnabled || grabThings == null
              || !elementSim.IsOnFire)
          {
             brainPnj.PnjGoTo(new PatrolState(brainPnj));
             return;
          }

          if (Time.time >= travelDeadline)
          {
             brainPnj.PnjGoTo(new PatrolState(brainPnj));
             return;
          }

          if (phase == Phase.GoToSource)
          {
             if (brainPnj.Move.PathFailed)
             {
                brainPnj.PnjGoTo(new PatrolState(brainPnj));
                return;
             }
             if (!brainPnj.Move.Arrived(0.5f)) return;
             float reach = brainPnj.Move.StoppingDistance + 0.5f;
             Vector3 offset = brainPnj.transform.position - resolutionSource.transform.position;
             offset.y = 0f;
             if (!ResolutionRules.InRange(offset.sqrMagnitude, reach))
             {
                brainPnj.PnjGoTo(new PatrolState(brainPnj));
                return;
             }
             if (grabThings.Grab(resolutionSource.gameObject))
             {
                phase = Phase.GoToProblem;
                travelDeadline = Time.time + brainPnj.Data.ResolutionTimeout;
                brainPnj.Move.MoveTo(elementSim.transform.position);
             }
             else if ((arrivedTimer += Time.deltaTime) > 1f)
                brainPnj.PnjGoTo(new PatrolState(brainPnj));
             return;
          }

          float distanceSquared = (elementSim.transform.position - brainPnj.transform.position).sqrMagnitude;
          if (ResolutionRules.InRange(distanceSquared, brainPnj.Data.Range))
          {
             brainPnj.Move.Stop();
             elementSim.AddHumidity(ResolutionRules.HumidityAmount(brainPnj.Data.HumidityPerSecond, Time.deltaTime));
          }
          else
             brainPnj.Move.Track(elementSim.transform.position);
       }

       public void ExitState(BrainPnj brainPnj)
       {
          if (phase == Phase.GoToProblem && grabThings != null) grabThings.UnGrab();
          var attraction = brainPnj.GetAptitude<ProblemAttraction>();
          if (attraction != null) attraction.DelayRetry(brainPnj.Data.ResolutionRetryDelay);
          Communication.EndAction(brainPnj);
       }

    }
}