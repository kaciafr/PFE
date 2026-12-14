namespace Goblfin.TrapSystem
{
    public enum Coating
    {
        Oil,
        Flour
    }

    public interface ICoatable
    {
        void Coat(Coating coating);
    }
}
