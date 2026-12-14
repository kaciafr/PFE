using System;
using System.Collections.Generic;
using Goblfin.Player;
using Goblfin.PnjSystem;
using Goblfin.State;
using UnityEngine;

namespace Goblfin
{
    public class RatTelekinesie : OverlapTrigger<PlayerManager>
    {
        public event Action TargetDetected;

        [field: SerializeField] public List<RatBrain> Brains { get; private set; }

        private PlayerManager currentPlayer;
        private Transform target;
        private bool isFearing;

        protected override Color GizmoColor => target == null ? Color.green : Color.red;

        private void Start()
        {
            foreach (var brain in GetComponentsInParent<RatBrain>())
            {
                if (!Brains.Contains(brain))
                {
                    Brains.Add(brain);
                }
            }
        }
        private void FixedUpdate()
        {
            if (currentPlayer == null) return;

            UpdateRatBehavior();
        }

        protected override void OnZoneEnter(PlayerManager gobflin)
        {
            base.OnZoneEnter(gobflin);
            currentPlayer = gobflin;
            target = gobflin.transform;
            isFearing = false;

            TargetDetected?.Invoke();
            UpdateRatBehavior();
        }

        protected override void OnZoneExit(PlayerManager gobflin)
        {
            base.OnZoneExit(gobflin);
            currentPlayer = null;
            target = null;
            isFearing = false;

            SendPatrol();
        }

        private void UpdateRatBehavior()
        {
            FireSource fireSource = currentPlayer.ObjectGrabbed != null
                ? currentPlayer.ObjectGrabbed.GetComponentInChildren<FireSource>()
                : null;

            if (fireSource != null)
            {
                if (!isFearing)
                {
                    isFearing = true;
                    SendFear(currentPlayer.ObjectGrabbed.transform);
                    Debug.Log("Fearing");
                }
            }
            else
            {
                if (isFearing || target != null)
                {
                    isFearing = false;
                    SendChase(target);
                    Debug.Log("Chase RatState");
                }
            }
        }

        private void SendPatrol()
        {
            foreach (var ratBrain in Brains)
            {
                ratBrain.RatGoTo(new RatPatrol());
            }
        }
        private void SendChase(Transform chaseTarget)
        {
            foreach (var ratBrain in Brains)
            {
                ratBrain.RatGoTo(new RatChase(chaseTarget));
            }
        }
        private void SendFear(Transform fearTarget)
        {
            Debug.Log("SendFear");
            foreach (var ratBrain in Brains)
            {
                ratBrain.RatGoTo(new RatFear(fearTarget));
            }
        }
    }
}