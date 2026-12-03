using Goblfin.PnjSystem;
using Runtime.Project.Scripts.Core;
using UnityEngine;

namespace Goblfin
{
	public class HotState : IElementState
	{
		public void Enter(ElementSimulation element)
		{
			Debug.Log("Entering HotState");
			element.vfxManager.VfxState(VFXManager.States.smoke);
		}

		public void Update(ElementSimulation element)
		{
			if (element.Heat > element.ElementData.Burn)
			{
				element.ChangeState(new BurningState());
			}

			if (element.Heat <= element.ElementData.Hot)
			{
				element.ChangeState(new NormalState());
			}
		}

		public void Exit(ElementSimulation element)
		{
		}
	}
}