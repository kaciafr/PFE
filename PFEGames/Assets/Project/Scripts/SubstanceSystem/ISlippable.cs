using System.Numerics;
using Vector3 = UnityEngine.Vector3;

namespace Goblfin.TrapSystem
{
    public interface ISlippable
    {
        void Slip(Vector3 direction);
    }
}