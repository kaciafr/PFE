namespace Goblfin
{
    public interface IMouseState
    {
        void Enter(MouseGroupe agent);
        void Update(MouseGroupe groupe, float dt);
        void Exit(MouseGroupe agent);
    }
}