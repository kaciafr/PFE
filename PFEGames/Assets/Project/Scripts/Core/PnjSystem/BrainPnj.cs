using System.Collections.Generic;
using UnityEngine;

namespace Goblfin.PnjSystem
{
    public abstract class BrainPnj
    {
        [Header("Settings")]
        [field:SerializeField] public Transform HouseTransform {get; private set;}
        [field:SerializeField] public List<PointTime> RoutinePattern {get; private set;} = new List<PointTime>();
        [field:SerializeField] public Animator Animator {get; private set;}
        
        [field:SerializeField, HideInInspector] public UnityEngine.AI.NavMeshAgent Agent {get; private set;}
        [Header("Aptitude")]
        [field:SerializeField, HideInInspector] public AuditionCast Audition {get; private set;}
        [field:SerializeField, HideInInspector] public VisionCone Vision {get; private set;}
        [field:SerializeField, HideInInspector] public KillZone KillZone {get; private set;}
        [field:SerializeField]  public bool IsAlertedBySound {get; private set;} = false;
    }
    
}