using Goblfin.PnjSystem.Logic;
using Goblfin.SoundSystem;
using UnityEngine;

namespace Goblfin.PnjSystem.Visuel
{
    public class AlertSoundFeedback : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)]
        private float detectionVolume = 1f;

        [SerializeField, Range(0f, 1f)]
        private float searchingVolume = 1f;

        [SerializeField, Range(0f, 1f)]
        private float calmVolume = 1f;

        private void OnEnable()
            => AlertManager.OnAlertStateChange += HandleAlertChanged;

        private void OnDisable()
            => AlertManager.OnAlertStateChange -= HandleAlertChanged;

        private void HandleAlertChanged(AlertStates level)
        {
            if (SoundManager.Instance == null) return;
            switch (level)
            {
                case AlertStates.Chasing:
                    SoundManager.Instance.PlayAlertSFX(
                        SoundAlertType.Chase, detectionVolume);
                    break;

                case AlertStates.Searching:
                    SoundManager.Instance.PlayAlertSFX(
                        SoundAlertType.Searching, searchingVolume);
                    break;

                case AlertStates.Calm:
                    SoundManager.Instance.PlayAlertSFX(
                        SoundAlertType.Calm, calmVolume);
                    break;
            }
        }
    }
}