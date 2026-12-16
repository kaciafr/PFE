namespace Goblfin.PnjSystem
{
	public interface IPnjStates
	{
		StatePriority Priority { get; }
		float AgentSpeed { get; }
		public void EnterState(BrainPnj humainBrain);
		public void UpdateState(BrainPnj brainPnj);
		public void ExitState(BrainPnj brainPnj );
	}
}