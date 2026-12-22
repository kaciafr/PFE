using Goblfin.SoundSystem;
using Goblfin.PnjSystem;
using Goblfin.CharactersSystem.Player;
using UnityEngine;

namespace Goblfin.Player.Component
{
    public class PlayerFootSteps : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float minVolume = 0.2f;
        [SerializeField, Range(0f, 1f)] private float maxVolume = 1f;

        [Header("References")]
        [SerializeField] private PlayerManager playerManager;
        [SerializeField] private BrainPnj brainPnj;
        [SerializeField] private PlayerAnimationEvents animEvents;

        [Header("PNJ Settings")]
        [SerializeField, Min(0.01f)] private float pnjSprintSpeed = 5f;

        private void Awake()
        {
            if (animEvents == null)
                animEvents = GetComponentInChildren<PlayerAnimationEvents>();
        }

        private void OnEnable()
        {
            if (animEvents != null)
                animEvents.Footstep += PlayStep;
        }

        private void OnDisable()
        {
            if (animEvents != null)
                animEvents.Footstep -= PlayStep;
        }

        private void PlayStep()
        {
            if (SoundManager.Instance == null) return;
            float speed;
            float maxSpeed;

            if (playerManager != null)
            {
                if (playerManager.Settings == null) return;
                speed = playerManager.HorizontalSpeed;
                maxSpeed = playerManager.Settings.Movement.SprintSpeed;
            }
            else if (brainPnj != null && brainPnj.Agent != null)
            {
                speed = brainPnj.Agent.velocity.magnitude;
                maxSpeed = pnjSprintSpeed;
            }
            else return;

            float t = Mathf.InverseLerp(0f, maxSpeed, speed);
            float volume = Mathf.Lerp(minVolume, maxVolume, t);

            SoundManager.Instance.PlaySFX(SoundType.Footstep, volume);
        }
    }
}