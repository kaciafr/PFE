using UnityEngine;

namespace Goblfin.PnjSystem.Runtime
{
	public class PnjAptitude : MonoBehaviour
	{
		protected BrainPnj humainBrain;
		
		public virtual void Init(BrainPnj humainBrain)
		{
			this.humainBrain = humainBrain;
		}
		
	}
}