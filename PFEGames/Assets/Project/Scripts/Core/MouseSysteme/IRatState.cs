namespace Goblfin
{
    public interface IRatState
    {
        public float  TargetSpeed { get; }
        public void EnterState(RatBrain rat);
        public void Update(RatBrain rat);
        public void Exit(RatBrain rat);
    }
}