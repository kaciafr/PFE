namespace Goblfin.PnjSystem
{
    public interface IPnjAnimation
    {
        bool IsWaiting { get; }
        bool Tick(float deltaTime);
        void BeginRoutine(string trigger, float duration);
        void CancelWait();
        void KnockOut();
        void BeginWakeUp();
        void Kick();
        void BeginThrow();
        void CancelThrow();
    }
}
