using Goblfin.PnjSystem.Runtime;
using Runtime.Project.Scripts.Core;
using UnityEngine;

namespace Goblfin.PnjSystem
{
   public class ProblemAttraction : PnjAptitude
   {
      [SerializeField] private float scanInterval = 0.25f;
      [SerializeField] private TypeOfProblem[] handledTypes = { TypeOfProblem.Burn, TypeOfProblem.Broke };

      private float nextProblemScan;
      private float nextResolutionScan;
      private VisionCone visionCone;

      private void Awake() => visionCone = GetComponent<VisionCone>();

      public void DelayRetry(float delay) => nextProblemScan = Time.time + delay;

      public bool TryFindProblem(out ElementSimulation target, out TypeOfProblem type)
      {
         target = null;
         type = default;

         if (visionCone == null || handledTypes == null || Time.time < nextProblemScan) return false;
         nextProblemScan = Time.time + scanInterval;

         float bestSqr = float.MaxValue;

         foreach (TypeOfProblem problem in handledTypes)
         {
            if (problem != TypeOfProblem.Burn) continue;
            foreach (ElementSimulation sim in ProblemRegistry.GetProblems(problem))
            {
               if (sim == null || !sim.IsOnFire || !sim.gameObject.activeInHierarchy) continue;

               float sqr = (sim.transform.position - transform.position).sqrMagnitude;
               if (sqr >= bestSqr) continue;

               if (visionCone.CanSeePoint(AimPoint(sim), sim.Root.transform))
               {
                  target = sim;
                  type = problem;
                  bestSqr = sqr;
               }
            }
         }

         return target != null;
      }
      public bool TryFindResolution(TypeOfResolution wanted, out ResolutionSource target)
      {
         target = null;

         if (visionCone == null || Time.time < nextResolutionScan) return false;
         nextResolutionScan = Time.time + scanInterval;

         float bestSqr = float.MaxValue;

         foreach (ResolutionSource source in ResolveRegistry.GetResolve(wanted))
         {
            if (source == null || !source.gameObject.activeInHierarchy) continue;

            float sqr = (source.transform.position - transform.position).sqrMagnitude;
            if (sqr >= bestSqr) continue;

            if (visionCone.CanSeePoint(source.transform.position + Vector3.up * 0.5f, source.transform))
            {
               target = source;
               bestSqr = sqr;
            }
         }

         return target != null;
      }

      private static Vector3 AimPoint(ElementSimulation sim) =>
         sim.Collider != null ? sim.Collider.bounds.center : sim.transform.position + Vector3.up * 0.5f;
   }
}