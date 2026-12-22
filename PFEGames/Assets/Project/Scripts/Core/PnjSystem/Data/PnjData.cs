using UnityEngine;

namespace Goblfin.PnjSystem.Data
{
    [CreateAssetMenu (fileName = "Data", menuName = "PnjSystem/Data")]
    public class PnjData : ScriptableObject
    {
        [field:SerializeField] public float GuardPatrolSpeed    { get; private set; } = 1f;
        [field:SerializeField] public float GuardChaseSpeed     { get; private set; } = 3;
        [field:SerializeField] public float TimeToBeSurprise    { get; private set; } = 0.3f;
        [field:SerializeField] public float WakeUpTime          { get; private set; } = 5f;
        [field:SerializeField] public int SearchPointCount      { get; private set; } = 3;
        [field:SerializeField] public float SearchRadius        { get; private set; } = 2f;        
        [field:SerializeField] public float SearchWaitPerPoint  { get; private set; } = 1.5f;
        [field:SerializeField] public float IsPlayerNoise       { get; private set; } = 0.8f; 
        [field:SerializeField] public float IsNotPlayerNoise    { get; private set; } = 0.5f; 
        
        [field: Header("Résolution")]
        [field: SerializeField, Min(0.1f)] public float ResolutionTimeout { get; private set; } = 30f;
        [field: SerializeField, Min(0f)] public float ResolutionRetryDelay { get; private set; } = 3f;
        [field: SerializeField, Min(0f)] public float SourceSearchRadius { get; private set; } = 5f;
        [field: SerializeField, Min(1)] public int SourceSearchPointCount { get; private set; } = 10;
        [field:SerializeField, Min(0f)] public float Range               { get; private set; } = 5f;
        [field:SerializeField, Min(0f)] public float HumidityPerSecond   { get; private set; } = 25f;
    }
}