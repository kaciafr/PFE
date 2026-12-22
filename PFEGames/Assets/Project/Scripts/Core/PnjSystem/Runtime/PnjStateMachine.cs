using System;
using Goblfin.PnjSystem.Logic;

namespace Goblfin.PnjSystem
{
    public class PnjStateMachine
    {
        private readonly BrainPnj settings;
        public event Action<BrainPnj, IPnjStates, IPnjStates> StateChanged;
        public IPnjStates Current { get; private set; }
        public PnjStateMachine(BrainPnj settings)=> this.settings = settings;
        
        public bool CanEnter(StatePriority priority) => TransitionRules.CanEnter(Current?.Priority, priority);
        public void RequestState(IPnjStates state)
        {
            if (state != null && CanEnter(state.Priority))
                PnjGoTo(state);
        }
        public void PnjGoTo(IPnjStates state)
        {
            if (state == null) return;
            var previous = Current;
            previous?.ExitState(settings);
            Current = state;
            state.EnterState(settings);
            if (Current != state) return;
            settings.Move.SetTargetSpeed(state.AgentSpeed);
            StateChanged?.Invoke(settings, previous, state);
        }

        public void Clear()
        {
            var previous = Current;
            previous?.ExitState(settings);
            Current = null;
            if (previous != null) StateChanged?.Invoke(settings, previous, null);
        }
        
        public void ForceState(IPnjStates state) => PnjGoTo(state);
        
        
        public void Update() => Current?.UpdateState(settings);
    }
}