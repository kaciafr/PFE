using System.Collections.Generic;
using Goblfin.PnjSystem.Utilities;
using UnityEngine;

namespace Goblfin.PnjSystem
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

       public FindAResolveState(ElementSimulation elementSim, TypeOfProblem problem)
       {
          this.problem = problem;
          this.elementSim = elementSim;
       }

       public void EnterState(BrainPnj brainPnj)
       {
          AgentSpeed = brainPnj.data.GuardPatrolSpeed;
          
          resolveAptitude = brainPnj.GetAptitude<ProblemAttraction>();
          brainPnj.Agent.isStopped = false;

          searchPoints = GameMetrix.SearchPointsGenerated(brainPnj.transform.position, 5f, 10);
          currentSearchIndex = 0;
          isWaiting = false;
          handedOver = false;
          nextScan = 0f;

          if (searchPoints.Count > 0)
             brainPnj.Agent.SetDestination(searchPoints[0]);
       }

       public void UpdateState(BrainPnj brainPnj)
       {
          if (elementSim == null || !elementSim.IsOnFire || searchPoints.Count == 0)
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
          else if (!brainPnj.Agent.pathPending && brainPnj.Agent.remainingDistance < 0.5f)
          {
             isWaiting = true;
             timer = brainPnj.data.SearchPointCount;
          }
       }

       public void ExitState(BrainPnj brainPnj)
       {
          if (!handedOver) Communication.EndAction(brainPnj);
       }

       private void GoToNextPoint(BrainPnj brainPnj)
       {
          currentSearchIndex = (currentSearchIndex + 1) % searchPoints.Count;
          isWaiting = false;
          brainPnj.Agent.SetDestination(searchPoints[currentSearchIndex]);
       }
    }
}