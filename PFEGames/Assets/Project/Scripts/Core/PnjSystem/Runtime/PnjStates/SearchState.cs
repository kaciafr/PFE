using System.Collections.Generic;
using Goblfin.PnjSystem.Logic;
using Goblfin.PnjSystem.Utilities;
using PrimeTween;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public class SearchState : IPnjStates
    {
	    public StatePriority Priority => StatePriority.Searching;
       public float AgentSpeed { get; set;}
       
       private float timer;
       private BrainPnj guard;
       private int currentSearchIndex;
       private Vector3 lastTargetPos;
       private List<Vector3> searchPoints = new List<Vector3>();
       private bool isWaiting;
       
       private int searchPointCount;
       public SearchState(BrainPnj guard, Vector3 lastTargetPos)
       {
          this.guard = guard;
          this.lastTargetPos = lastTargetPos;
       }
       public void EnterState(BrainPnj brainPnj)
       {
          searchPointCount = brainPnj.Data.SearchPointCount;
          AgentSpeed = brainPnj.Data.GuardPatrolSpeed;
          var radius = brainPnj.Data.SearchRadius;
          
          timer = 0f;
          currentSearchIndex = 0;
          isWaiting = false;
          
          searchPoints = GameMetrix.SearchPointsGenerated(lastTargetPos, radius, searchPointCount);

          if (searchPoints.Count > 0)
             brainPnj.Move.MoveTo(searchPoints[0]);
       }

       public void UpdateState(BrainPnj brainPnj)
       {
          if (searchPoints.Count == 0)
          {
             brainPnj.PnjGoTo(new PatrolState(guard));
             return;
          }

          if (isWaiting)
          {
             timer -= Time.deltaTime;
             if (timer <= 0f)
                GoToNextPoint(brainPnj);
          }
          else
          {
             if (brainPnj.Move.PathFailed || brainPnj.Move.HasArrived)
             {
                isWaiting = true;
                timer = brainPnj.Data.SearchWaitPerPoint;
             }
          }
       }

       public void ExitState(BrainPnj brainPnj)
       {
       }
       
       private void GoToNextPoint(BrainPnj brainPnj )
       {
          currentSearchIndex++;

          if (currentSearchIndex >= searchPoints.Count)
          {
             brainPnj.PnjGoTo(new PatrolState(guard));
             return;
          }

          isWaiting = false;
          brainPnj.Move.MoveTo(searchPoints[currentSearchIndex]);
       }
    }
}