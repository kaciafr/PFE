namespace Goblfin.TrapSystem
{
    public interface IBlindable
    {
        bool IsBlind { get; }
        void Blind(float duration);
    }
}
