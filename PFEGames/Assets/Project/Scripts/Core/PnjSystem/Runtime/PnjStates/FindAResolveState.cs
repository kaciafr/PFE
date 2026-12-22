using System.Collections.Generic;
using Goblfin.PnjSystem.Logic;
using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
    public class FindAResolveState : IPnjStates
    {
       public StatePriority Priority => StatePriority.Resolve;
       public float AgentSpeed { set; get; }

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
       private float deadline;

       public FindAResolveState(ElementSimulation elementSim, TypeOfProblem problem)
       {
          this.problem = problem;
          this.elementSim = elementSim;
       }

       public void EnterState(BrainPnj brainPnj)
       {
          AgentSpeed = brainPnj.Data.GuardPatrolSpeed;
          
          resolveAptitude = brainPnj.GetAptitude<ProblemAttraction>();

          searchPoints = GameMetrix.SearchPointsGenerated(brainPnj.transform.position,
             brainPnj.Data.SourceSearchRadius, brainPnj.Data.SourceSearchPointCount);
          currentSearchIndex = 0;
          isWaiting = false;
          handedOver = false;
          nextScan = 0f;
          deadline = Time.time + brainPnj.Data.ResolutionTimeout;

          if (searchPoints.Count > 0)
             brainPnj.Move.MoveTo(searchPoints[0]);
       }

       public void UpdateState(BrainPnj brainPnj)
       {
          if (elementSim == null || !elementSim.isActiveAndEnabled || !elementSim.IsOnFire
              || resolveAptitude == null || searchPoints.Count == 0 || Time.time >= deadline)
          {
             brainPnj.PnjGoTo(new PatrolState(brainPnj));
             return;
          }

          if (Time.time >= nextScan)
          {
             nextScan = Time.time + ScanInterval;

             if (resolveAptitude != null
                 && resolveAptitude.TryFindResolution(ResolveRegistry.WhatForWhat(problem), out ResolutionSource source))
             {
                handedOver = true;
                brainPnj.PnjGoTo(new ResolveState(elementSim, source));
                return;
             }
          }
          

          if (isWaiting)
          {
             timer -= Time.deltaTime;
             if (timer <= 0f) GoToNextPoint(brainPnj);
          }
          else if (brainPnj.Move.PathFailed || brainPnj.Move.Arrived(0.5f))
          {
             isWaiting = true;
             timer = brainPnj.Data.SearchWaitPerPoint;
          }
       }

       public void ExitState(BrainPnj brainPnj)
       {
          if (handedOver) return;
          if (resolveAptitude != null) resolveAptitude.DelayRetry(brainPnj.Data.ResolutionRetryDelay);
          Communication.EndAction(brainPnj);
       }

       private void GoToNextPoint(BrainPnj brainPnj)
       {
          currentSearchIndex = (currentSearchIndex + 1) % searchPoints.Count;
          isWaiting = false;
          brainPnj.Move.MoveTo(searchPoints[currentSearchIndex]);
       }
    }
}