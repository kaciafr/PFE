using System;
using System.Collections.Generic;
using UnityEngine;

namespace Goblfin
{
    public abstract class SpriteFacePart<T> : FacePart<T> where T : struct, Enum
    {
        [Serializable]
        public struct Entry
        {
            public T expression;
            public Sprite sprite;
        }

        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Entry[] entries;

        private Dictionary<T, Sprite> lookup;

        protected virtual void Awake()
        {
            lookup = new Dictionary<T, Sprite>();
            foreach (Entry entry in entries)
                lookup[entry.expression] = entry.sprite;
        }

        protected override void Apply(T expression)
        {
            if (lookup.TryGetValue(expression, out Sprite sprite))
                spriteRenderer.sprite = sprite;
        }
    }
}