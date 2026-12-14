using System.Collections.Generic;
using Goblfin.Player;
using PrimeTween;
using UnityEngine;

namespace Goblfin.Gameplay
{
    public class ShadowZone : MonoBehaviour
    {

        [SerializeField] private float skinDarkness =0.4f;
        [SerializeField] private float eyesGlowMultiplier= 3f;
        [SerializeField] private float fadeDuration = 0.4f ;
        
        private static readonly int LightnessId = Shader.PropertyToID("_Lightness");
        private static readonly int EyesGlowId = Shader.PropertyToID("_EmissionIntensity");
        
        private readonly List<Material> skins = new List<Material>();
        private readonly List<float> skinsBase = new List<float>();
        private readonly List<Material> eyes = new List<Material>();
        private readonly List<float> eyesBase = new List<float>();

        private PlayerManager current;
        private Tween fade;
        private float amount;
        



        private void Reste()
        {
            GetComponent<Collider>().isTrigger = true;

        }
        
        private void OnTriggerEnter(Collider other)
        {
            PlayerManager player = other.GetComponentInParent<PlayerManager>();
            if (player == null || player == current) return;
            current = player;
            Collect(player);
            FadeTo(1f);
        }

        private void FadeTo(float f)
        {
            if (fade.isAlive) fade.Stop();
            fade = Tween.Custom(amount, f, fadeDuration, Apply, Ease.OutQuad);
        }

        private void Collect(PlayerManager player)
        {
            if (fade.isAlive) fade.Stop();
            Apply(0f);

            skins.Clear();
            skinsBase.Clear();
            eyes.Clear();
            eyesBase.Clear();

            foreach (Renderer rend in player.GetComponentsInChildren<Renderer>())
            {
                foreach (Material mat in rend.materials)
                {
                    if (mat.HasProperty(LightnessId))
                    {
                        skins.Add(mat);
                        skinsBase.Add(mat.GetFloat(LightnessId));
                    }
                    if (mat.HasProperty(EyesGlowId))
                    {
                        eyes.Add(mat);
                        eyesBase.Add(mat.GetFloat(EyesGlowId));
                    }
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerManager player = other.GetComponentInParent<PlayerManager>();
            if (player == null || player != current) return;

            current = null;
            FadeTo(0f);

        }
        private void Apply(float t)
        {
            amount = t;

            for (int i = 0; i < skins.Count; i++)
                skins[i].SetFloat(LightnessId, Mathf.Lerp(skinsBase[i], skinsBase[i] * skinDarkness, t));

            for (int i = 0; i < eyes.Count; i++)
                eyes[i].SetFloat(EyesGlowId, Mathf.Lerp(eyesBase[i], eyesBase[i] * eyesGlowMultiplier, t));
        }
        
        private void OnDisable()
        {
            if (fade.isAlive) fade.Stop();
            Apply(0f);
        }
    }
}
