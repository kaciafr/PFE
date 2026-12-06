using Goblfin.CharactersSystem.Player;
using Goblfin.CharactersSystem.Player.States;
using Goblfin.Player;
using Goblfin.Player.States;
using UnityEngine;

namespace Goblfin
{
    public class PlayerFaceBrain : MonoBehaviour
    {
        [SerializeField] private Vector2 blinkInterval = new Vector2(2f, 5f);
        private PlayerManager player;
        private PlayerStateMachine sm;
        
        private void Awake ()
        {
            player = GetComponent<PlayerManager>();
            sm = GetComponent<PlayerStateMachine>();
        }

        private void Start()
        {
            BlinkLoop();
        }


        private void OnEnable() => sm.StateChanged += OnStateChanged;
        private void OnDisable() => sm.StateChanged -= OnStateChanged;

        private void OnStateChanged(PlayerState state)
        {
            (EyesExpression eyes, MouthExpression mouth) = state switch
            {
                PlayerSprintState or PlayerClimbState or PlayerClimbState or PlayerGrabState or PlayerThrowObjectState or PlayerClimbTopState or GrabRagdollBodyState => (EyesExpression.Effort, MouthExpression.Effort),
                PlayerCrouchState => (EyesExpression.Tense , MouthExpression.Tense),
                PlayerHideState => (EyesExpression.Shine , MouthExpression.Tense),
                PlayerDialogueState => (EyesExpression.Neutral, MouthExpression.Talking),
                PlayerDieState => (EyesExpression.Closed, MouthExpression.Shocked),
                _
                    => (EyesExpression.Neutral, MouthExpression.Neutral)
            };
            player.Face.SetFace(eyes, mouth);
        }
        
        
        private async void BlinkLoop()
        {
            try
            {
                while (true)
                {
                    await Awaitable.WaitForSecondsAsync(Random.Range(blinkInterval.x, blinkInterval.y), destroyCancellationToken);
                    if (sm.Current is not PlayerDieState)
                        player.Face.Blink();
                }
            }
            catch (System.OperationCanceledException) { }
        }    }
}