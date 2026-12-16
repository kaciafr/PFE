using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin.PnjSystem
{
	public static class GameMetrix
	{
		public static List<Vector3> SearchPointsGenerated(Vector3 center, float radius, int count)
		{
			List<Vector3> points = new List<Vector3>();

			for (int i = 0; i < count; i++)
			{
				Vector3 randomOffset = Random.insideUnitSphere * radius;
				randomOffset.y = 0;

				Vector3 candidate = center + randomOffset;

				if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, radius, NavMesh.AllAreas))
				{
					points.Add(hit.position);
				}
			}
			return points;
		}

	}
}