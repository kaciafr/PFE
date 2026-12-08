using System.Collections.Generic;
using UnityEngine;

namespace Goblfin.PuzzleSystem
{
    [RequireComponent(typeof(BoxCollider))]
    public class WeightCondition : ConditionBase
    {
        [SerializeField] private float weightrequirement = 15f;
        public override bool isMet => total >= weightrequirement;

        private readonly HashSet<Weight> onPlate = new();
        private readonly Collider[] hits = new Collider[64];
        private BoxCollider box;
        private float total;

        private void Awake()
        {
            box = GetComponent<BoxCollider>();
        }

        private void FixedUpdate()
        {
            bool wasMet = isMet;

            Vector3 center = transform.TransformPoint(box.center);
            Vector3 halfSize = Vector3.Scale(box.size, transform.lossyScale) * 0.5f;
            int count = Physics.OverlapBoxNonAlloc(center, halfSize, hits, transform.rotation, ~0, QueryTriggerInteraction.Ignore);

            onPlate.Clear();
            total = 0f;
            for (int i = 0; i < count; i++)
            {
                Weight weight = hits[i].GetComponentInParent<Weight>();
                if (weight != null && onPlate.Add(weight))
                    total += weight.kg;
            }

            if (wasMet != isMet) NotifyChanged();
        }
    }
}
