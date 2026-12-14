using System.Numerics;

namespace Goblfin.TrapSystem
{
    public interface ISoap
    {
        bool isSlide { get; }
        public void Slide(Vector3 direction);
    }
}