namespace Goblfin.PnjSystem.Logic
{
	public enum StatePriority
	{
		NullPriority   = 0,
		Searching      = 5,
		UnBlockProblem = 6,
		Resolve        = 10,
		Intrigue       = 20,
		Suspicious     = 30,
		Following      = 40,
		Chase          = 90,
		KaijuPriority  = 100,
	}

	public static class TransitionRules
	{
		public static bool CanEnter(StatePriority? current, StatePriority requested)
			=> !current.HasValue || requested > current.Value;
	}
}