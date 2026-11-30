using Goblfin.CharactersSystem.Player.Interface;
using Goblfin.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Goblfin
{
    public class HandPrintReveal : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float fadeSpeed = 3f;

        private DecalProjector[] decals;
        private IInteractable interactable;
        private Rigidbody throwable;
        private PlayerManager player;
        private float alpha;

        private void Awake()
        {
            decals = GetComponentsInChildren<DecalProjector>();
            interactable = GetComponentInParent<IInteractable>();
            throwable = GetComponentInParent<Rigidbody>();
            player = FindFirstObjectByType<PlayerManager>();
            ApplyAlpha();
        }

        private void Update()
        {
            if (player == null) return;

            bool detected = (interactable != null && player.Sensor.InteractableInFront == interactable)
                         || (throwable != null && player.Sensor.ThrowableInFront == throwable);

            alpha = Mathf.MoveTowards(alpha, detected ? 1f : 0f, fadeSpeed * Time.deltaTime);
            ApplyAlpha();
        }

        private void ApplyAlpha()
        {
            foreach (DecalProjector decal in decals)
                decal.fadeFactor = alpha;
        }
    }
}
