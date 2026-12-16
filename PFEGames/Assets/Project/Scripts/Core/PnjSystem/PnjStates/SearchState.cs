using System.Collections.Generic;
using Goblfin.PnjSystem.Utilities;
using PrimeTween;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class SearchState : IPnjStates
    {
	    public StatePriority Priority => StatePriority.Searching;
       public float AgentSpeed => GameMetrix.GuardPatrolSpeed;
       private float timer;
       private HumainBrain guard;
       private int currentSearchIndex;
       private Vector3 lastTargetPos;
       private List<Vector3> searchPoints = new List<Vector3>();
       private bool isWaiting;

       private int searchPointCount = GameMetrix.SearchPointCount;
       public SearchState(HumainBrain guard, Vector3 lastTargetPos)
       {
          this.guard = guard;
          this.lastTargetPos = lastTargetPos;
       }

       public void EnterState(HumainBrain humainBrain)
       { 
          timer = 0f;
          currentSearchIndex = 0;
          isWaiting = false;
          
          searchPointCount += 1;
          searchPoints = GameMetrix.SearchPointsGenerated(lastTargetPos, GameMetrix.SearchRadius, searchPointCount);

          if (searchPoints.Count > 0)
             humainBrain.Agent.SetDestination(searchPoints[0]);
          
       }

       public void UpdateState(HumainBrain humainBrain)
       {
          if (searchPoints.Count == 0)
          {
             humainBrain.PnjGoTo(new PatrolState(guard));
             return;
          }

          if (isWaiting)
          {
             timer -= Time.deltaTime;
             if (timer <= 0f)
                GoToNextPoint(humainBrain);
          }
          else
          {
             if (!humainBrain.Agent.pathPending && humainBrain.Agent.remainingDistance < 0.5f)
             {
                isWaiting = true;
                timer = GameMetrix.SearchWaitPerPoint;
             }
          }
       }

       public void ExitState(HumainBrain humainBrain)
       {
          guard.Agent.speed = GameMetrix.GuardPatrolSpeed;
       }
       
       private void GoToNextPoint(HumainBrain humainBrain)
       {
          currentSearchIndex++;

          if (currentSearchIndex >= searchPoints.Count)
          {
             humainBrain.PnjGoTo(new PatrolState(guard));
             return;
          }

          isWaiting = false;
          humainBrain.Agent.SetDestination(searchPoints[currentSearchIndex]);
       }
    }
}