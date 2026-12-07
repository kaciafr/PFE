using System;
using System.Collections.Generic;
using Goblfin.Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Goblfin
{
    public class MouseGroupe : MonoBehaviour
    {
        [Header("Souris")] [SerializeField] private List<Transform> allMouse = new List<Transform>();

        [Header("Déplacement")] [SerializeField]
        private float minSpeed = 1.5f;

        [field: SerializeField] public float maxSpeed = 2.5f;
        [field: SerializeField] public float arriveDistance = 0.05f;
        [field: SerializeField] public float turnSpeed = 12f;

        [Header("Pause aux extrémités")] 
        [field: SerializeField] public float MinWait{ get; set; } = 0.2f;

        [field: SerializeField] public float MaxWait{ get; set; } = 1.5f;

        [field: SerializeField] public IMouseState MouseState { get; set; }

        public MouseAgent[] Agents{ get; set; }
        [field: SerializeField] public MouseBeam[] Beams{ get; set; }

        public MouseGroupe(MouseAgent[] agents)
        {
            this.Agents = agents;
        }

        [field: SerializeField] public float ArriveSqr{ get; set; }

        private void Start()
        {
            
            ArriveSqr = arriveDistance * arriveDistance;

            MousePoint[] allPoints = FindObjectsByType<MousePoint>(FindObjectsSortMode.None);

            Agents = new MouseAgent[allMouse.Count];

            for (int i = 0; i < Agents.Length; i++)
            {
                MousePoint start = GetNearestPoint(allMouse[i].position, allPoints);

                Agents[i] = new MouseAgent
                {
                    mouseTransform = allMouse[i],
                    currentMousePoint = start,
                    targetMousePoint = NextPoint(start),
                    speed = Random.Range(minSpeed, maxSpeed),
                    waitTimer = Random.Range(MinWait, MaxWait)
                };
            }

            Beams = FindObjectsByType<MouseBeam>(FindObjectsSortMode.None);


            foreach (MouseBeam beam in Beams)
            {
                beam.GobflinInZone += ChaseMode;
                beam.GobflinOutZone += ChillMode;
            }
            MouseGoTo(new PatrolState());
        }

        private void OnDestroy()
        {
            if (Beams == null) return;
            foreach (MouseBeam beam in Beams)
            {
                if (beam == null) continue;
                beam.GobflinInZone -= ChaseMode;
                beam.GobflinOutZone -= ChillMode;
                beam.DangerInZone -= FearMode;
                beam.DangerOutZone -= ChillMode;
            }
        }

        private void FearMode(Transform obj)
        {
            MouseGoTo(new FearState());
        }

        private void ChaseMode(PlayerManager target)
        {
            if(MouseState is not FearState)
                MouseGoTo(new AttackState(target));
        }

        private void ChillMode()
        {
            if(MouseState is not FearState)
                MouseGoTo(new PatrolState());
        }

        public void MouseGoTo(IMouseState state)
        {
            MouseState?.Exit(this);
            MouseState = state;
            MouseState?.Enter(this);

        }

        private void Update()
        {
            MouseState?.Update(this,Time.deltaTime);
        }
        public MousePoint NextPoint(MousePoint current)
        {
            if (current == null || current.Beam == null) return current;

            List<MousePoint> points = current.Beam.MousePoints;
            if (points.Count < 2) return current;

            MousePoint next;
            do
            {
                next = points[Random.Range(0, points.Count)];
            } while (next == current);

            return next;
        }
        public MousePoint GetNearestPoint(Vector3 position, MousePoint[] points)
        {
            MousePoint best = null;
            float bestSqr = float.MaxValue;

            for (int i = 0; i < points.Length; i++)
            {
                float sqr = (points[i].Position - position).sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = points[i];
                }
            }

            return best;
        }
    }
}