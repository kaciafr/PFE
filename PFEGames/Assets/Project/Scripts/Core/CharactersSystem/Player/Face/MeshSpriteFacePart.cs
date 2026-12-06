using System;
using System.Collections.Generic;
using UnityEngine;

namespace Goblfin
{
    public abstract class MeshSpriteFacePart<T> : FacePart<T> where T : struct, Enum
    {
        [Serializable]
        public struct Entry
        {
            public T expression;
            public Sprite sprite;
        }

        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private int materialIndex;
        [SerializeField] private string textureProperty = "_BaseMap";
        [SerializeField] private string rectProperty = "_BaseMap_ST";
        [SerializeField] private bool rotate180;
        [SerializeField] private Entry[] entries;

        private Dictionary<T, Sprite> lookup;
        private MaterialPropertyBlock block;
        private int textureId;
        private int rectId;

        protected virtual void Awake()
        {
            block = new MaterialPropertyBlock();
            textureId = Shader.PropertyToID(textureProperty);
            rectId = Shader.PropertyToID(rectProperty);

            lookup = new Dictionary<T, Sprite>();
            foreach (Entry entry in entries)
                lookup[entry.expression] = entry.sprite;
        }

        protected override void Apply(T expression)
        {
            targetRenderer.GetPropertyBlock(block, materialIndex);
            block.Clear();

            if (lookup.TryGetValue(expression, out Sprite sprite) && sprite != null)
            {
                block.SetTexture(textureId, sprite.texture);
                block.SetVector(rectId, GetScaleOffset(sprite));
            }

            targetRenderer.SetPropertyBlock(block, materialIndex);
        }

        private Vector4 GetScaleOffset(Sprite sprite)
        {
            Texture2D texture = sprite.texture;
            Rect rect = sprite.textureRect;

            float scaleX = rect.width / texture.width;
            float scaleY = rect.height / texture.height;
            float offsetX = rect.x / texture.width;
            float offsetY = rect.y / texture.height;

            if (rotate180)
                return new Vector4(-scaleX, -scaleY, offsetX + scaleX, offsetY + scaleY);

            return new Vector4(scaleX, scaleY, offsetX, offsetY);
        }
    }
}
