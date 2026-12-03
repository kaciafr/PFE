using Runtime.Project.Scripts.Core;
using UnityEngine;

namespace Goblfin
{
    public class NormalState : IElementState
    {
	    private Health currentHealth;
	    
        public void Enter(ElementSimulation element)
        {
            Debug.Log("Entering NormalState");
            element.vfxManager.VfxState(VFXManager.States.normal);
        }

        public void Update(ElementSimulation element)
        {
            if (element.Heat > element.ElementData.Hot)
            {
                element.ChangeState(new HotState());
            }
            
            if (element.Humidity > element.ElementData.Frozen)
            {
                if (!element.ElementData.IsLiquid)
                {
                    element.Collider.isTrigger = false;
                }
                element.ChangeState(new FrozenState());
            }
        }

        public void Exit(ElementSimulation element)
        {
        }
    }
}
