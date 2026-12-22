using System.Collections.Generic;
using Goblfin.PnjSystem.Runtime;
using UnityEngine;

namespace Goblfin.PnjSystem
{
	public static class PnjRegistry
	{
		private static readonly List<HumainBrain> all = new List<HumainBrain>();
		private static readonly List<HumainBrain> pursuing = new();
		public static IReadOnlyList<HumainBrain> Pursuing => pursuing;
		public static IReadOnlyList<HumainBrain> All => all;

		public static void Register(HumainBrain humainBrain)
		{
			if (all.Contains(humainBrain)) return;
			all.Add(humainBrain);
			humainBrain.StateChanged += UpdatePursuit;
			UpdatePursuit(humainBrain, null, humainBrain.PnjStates);
		}

		public static void Unregister(HumainBrain guard)
		{
			guard.StateChanged -= UpdatePursuit;
			all.Remove(guard);
			pursuing.Remove(guard);
		}

		private static void UpdatePursuit(BrainPnj brain, IPnjStates previous, IPnjStates current)
		{
			if (brain is not HumainBrain guard) return;
			if (current is ChaseState && guard.isActiveAndEnabled)
			{
				if (!pursuing.Contains(guard)) pursuing.Add(guard);
			}
			else if (previous is ChaseState) pursuing.Remove(guard);
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reset()
		{
			foreach (var guard in all)
				if (guard != null) guard.StateChanged -= UpdatePursuit;
			all.Clear();
			pursuing.Clear();
		}
	}
}