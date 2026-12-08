using Goblfin;
using Goblfin.TrapSystem;
using UnityEngine;

public class OilPuddle : MonoBehaviour
{
    [SerializeField] private ElementSimulation element;
    [SerializeField] private GameObject fireZone;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<ISlippable>() is { } target)
            target.Slip(other.transform.forward);
    }

    private void Update()
    {
        fireZone.SetActive(element.IsOnFire);
    }
}