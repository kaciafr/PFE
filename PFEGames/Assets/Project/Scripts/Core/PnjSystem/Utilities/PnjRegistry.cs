using System.Collections.Generic;
using UnityEngine;

namespace Goblfin.PnjSystem
{
	public static class PnjRegistry
	{
		private static readonly List<HumainBrain> all = new List<HumainBrain>();
		public static IReadOnlyList<HumainBrain> All => all;

		public static void Register(HumainBrain humainBrain)
		{
			if (!all.Contains(humainBrain)) all.Add(humainBrain);
		}

		public static void Unregister(HumainBrain humainBrain) => all.Remove(humainBrain);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reset() => all.Clear();
	}
}