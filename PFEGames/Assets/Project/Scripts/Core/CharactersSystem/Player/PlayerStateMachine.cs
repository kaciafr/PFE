
using Goblfin.CharactersSystem.Player.States;
using Goblfin.Player;
using Goblfin.Player.States;
using UnityEngine;
using System;

namespace Goblfin.CharactersSystem.Player
{
    [RequireComponent(typeof(PlayerManager))]
    public class PlayerStateMachine : MonoBehaviour
    {
        public PlayerManager Player { get; private set; }
        public PlayerState Current { get; private set; }

        public PlayerIdleState IdleState { get; private set; }
        public PlayerMoveState MoveState { get; private set; }
        public PlayerSprintState SprintState { get; private set; }
        public PlayerCrouchState CrouchState { get; private set; }
        public PlayerJumpState JumpState { get; private set; }
        public PlayerClimbState ClimbState { get; private set; }
        public PlayerClimbTopState ClimbTopState { get; private set; }
        public PlayerGrabState GrabState { get; private set; }
        public GrabRagdollBodyState GrabRagdollState { get; private set; }
        public PlayerInteractObjectState InteractObjectState { get; private set; }
        public PlayerInteractState InteractState { get; private set; }

        public PlayerThrowObjectState ThrowState { get; private set; }

        public PlayerDieState DieState { get; private set; }
        
        public PlayerLandState LandState { get; private set; }
        
        public PlayerDialogueState DialogueState { get; private set; }
        public PlayerHideState HideState { get; private set; }
        
        public PlayerFallState FallState { get; private set; }
        
        public event Action<PlayerState> StateChanged;
        
        private void Awake()
        {
            Player = GetComponent<PlayerManager>();

            IdleState = new PlayerIdleState();
            MoveState = new PlayerMoveState();
            SprintState = new PlayerSprintState();
            CrouchState = new PlayerCrouchState();
            JumpState = new PlayerJumpState();
            ClimbState = new PlayerClimbState();
            ClimbTopState = new PlayerClimbTopState();
            GrabState = new PlayerGrabState();
            GrabRagdollState = new GrabRagdollBodyState();
            InteractObjectState = new PlayerInteractObjectState();
            InteractState = new PlayerInteractState();
            DieState = new PlayerDieState();
            ThrowState = new PlayerThrowObjectState();
            DialogueState = new PlayerDialogueState();
            HideState = new PlayerHideState();
            LandState = new PlayerLandState();
            FallState = new PlayerFallState();
        }

        private void Start()
        {
            SwitchState(IdleState);
        }

        private void Update()
        {
            Current?.Tick(this);
        }

        private void FixedUpdate()
        {
            Current?.FixedTick(this);
        }

        public void SwitchState(PlayerState nextState)
        {
            if (Player.IsHolding &&
                (nextState == IdleState || nextState == MoveState || nextState == SprintState))
                nextState = ThrowState;

            if (nextState == null || nextState == Current) return;

            Current?.Exit(this);
            Current = nextState;
            Current.Enter(this);
            StateChanged?.Invoke(Current);
        }
    }
}