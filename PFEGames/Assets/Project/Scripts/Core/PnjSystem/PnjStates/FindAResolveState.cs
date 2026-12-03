using System.Collections.Generic;
using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class FindAResolveState : IPnjStates
    {
       public StatePriority Priority => StatePriority.Resolve;
       public float AgentSpeed => GameMetrix.GuardChaseSpeed;

       private const float ScanInterval = 0.25f;

       private readonly TypeOfProblem problem;
       private readonly ElementSimulation elementSim;
       private ProblemAttraction resolveAptitude;
       private List<Vector3> searchPoints;
       private int currentSearchIndex;
       private bool isWaiting;
       private bool handedOver;
       private float timer;
       private float nextScan;

       public FindAResolveState(ElementSimulation elementSim, TypeOfProblem problem)
       {
          this.problem = problem;
          this.elementSim = elementSim;
       }

       public void EnterState(BrainPnj brain)
       {
          resolveAptitude = brain.GetAptitude<ProblemAttraction>();

          brain.Agent.isStopped = false;

          searchPoints = GameMetrix.SearchPointsGenerated(brain.transform.position, 5f, 10);
          currentSearchIndex = 0;
          isWaiting = false;
          handedOver = false;
          nextScan = 0f;

          if (searchPoints.Count > 0)
             brain.Agent.SetDestination(searchPoints[0]);
       }

       public void UpdateState(BrainPnj brain)
       {
          if (elementSim == null || !elementSim.IsOnFire || searchPoints.Count == 0)
          {
             brain.PnjGoTo(new PatrolState(brain));
             return;
          }

          if (Time.time >= nextScan)
          {
             nextScan = Time.time + ScanInterval;

             if (resolveAptitude != null
                 && resolveAptitude.TryFindResolution(ResolveRegistry.WhatForWhat(problem), out ResolutionSource source))
             {
                handedOver = true;
                brain.PnjGoTo(new ResolveState(elementSim, source));
                return;
             }
          }
          

          if (isWaiting)
          {
             timer -= Time.deltaTime;
             if (timer <= 0f) GoToNextPoint(brain);
          }
          else if (!brain.Agent.pathPending && brain.Agent.remainingDistance < 0.5f)
          {
             isWaiting = true;
             timer = GameMetrix.SearchWaitPerPoint;
          }
       }

       public void ExitState(BrainPnj brain)
       {
          brain.Agent.speed = GameMetrix.GuardPatrolSpeed;
          if (!handedOver) Communication.EndAction(brain);
       }

       private void GoToNextPoint(BrainPnj brain)
       {
          currentSearchIndex = (currentSearchIndex + 1) % searchPoints.Count;
          isWaiting = false;
          brain.Agent.SetDestination(searchPoints[currentSearchIndex]);
       }
    }
}