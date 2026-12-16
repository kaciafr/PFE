namespace Goblfin.PnjSystem
{
    public class PnjStateMachine
    {
        private readonly BrainPnj settings;
        public IPnjStates Current { get; private set; }
        public PnjStateMachine(BrainPnj settings)=> this.settings = settings;
        
        public bool CanEnter(StatePriority priority) => Current == null || priority > Current.Priority;
        public void RequestState(IPnjStates state)
        {
            if(CanEnter(state.Priority))
                PnjGoTo(state);
        }
        public void PnjGoTo(IPnjStates state)
        {
            Current?.ExitState(settings);
            Current = state;
            settings.Move.SetTargetSpeed(state.AgentSpeed);
            Current?.EnterState(settings);
        }
        
        public void ForceState(IPnjStates state) => PnjGoTo(state);
        
        
        public void Update() => Current?.UpdateState(settings);
    }
}