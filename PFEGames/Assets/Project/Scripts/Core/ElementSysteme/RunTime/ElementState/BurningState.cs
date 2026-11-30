using Runtime.Project.Scripts.Core;
using UnityEngine;

namespace Goblfin
{
	public class BurningState: IElementState
	{
		private Health currentHealth;
		public void Enter(ElementSimulation element)
		{
			Debug.Log("Entering BurningState");
			
			currentHealth = element.GetInfo<Health>();
			element.vfxManager.VfxState(VFXManager.States.fire);
		}

		public void Update(ElementSimulation element)
		{
			currentHealth.TakeDamageEnv(element.ElementData.HitPower);
			element.FirePropagation();
			if (element.Heat <= 0.1f)
			{
				element.ChangeState(new NormalState());
			}
		}

		public void Exit(ElementSimulation element)
		{
		}
	}
}