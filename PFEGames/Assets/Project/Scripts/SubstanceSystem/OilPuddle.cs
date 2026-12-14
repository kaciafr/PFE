using Goblfin;
using Goblfin.TrapSystem;
using UnityEngine;

public class OilPuddle : MonoBehaviour
{
    [SerializeField] private ElementSimulation element;
    [SerializeField] private float lifetime = 8f;
    [SerializeField] private float shrinkDuration = 1f;

    private float age;
    private Vector3 startScale;

    private void Start() => startScale = transform.localScale;

    private void Update()
    {
        if (element != null && element.IsOnFire) return;

        age += Time.deltaTime;

        float remaining = lifetime - age;
        if (remaining <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        if (remaining < shrinkDuration)
            transform.localScale = startScale * (remaining / shrinkDuration);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<ICoatable>() is { } coatable)
            coatable.Coat(Coating.Oil);

        if (other.GetComponentInParent<ISlippable>() is not { } target) return;
        if (other.GetComponentInParent<IBlindable>() is { IsBlind: false }) return;

        target.Slip(other.transform.forward);
    }

    [ContextMenu("Test : allumer")]
    private void TestIgnite() => element.AddHeat(500f);
}
