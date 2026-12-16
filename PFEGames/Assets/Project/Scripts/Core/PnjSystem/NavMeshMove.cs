using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

namespace Goblfin.PnjSystem
{
    public class NavMeshMove : Move
    {
        private NavMeshAgent agent;
        private float targetSpeed;
        private bool Ready => agent.enabled && agent.isOnNavMesh;
        private void Awake() => agent = GetComponent<NavMeshAgent>();

        private void Update()
        {
            if(!agent.enabled)return;
            float speed = targetSpeed > agent.speed ? 3 : 8;
            agent.speed = Mathf.MoveTowards(agent.speed, targetSpeed, speed * Time.deltaTime);
        }

        public override void MoveTo(Vector3 destination)
        {
            if(!Ready)return;
            agent.isStopped = false;
            agent.SetDestination(destination);
        }

        public override void Stop()
        {
            if(Ready) agent.isStopped = true;
        }
        

        public override void SetTargetSpeed(float speed) => targetSpeed = speed;

        public override bool HasArrived => Ready && !agent.pathPending 
                                                 && agent.remainingDistance <= agent.stoppingDistance;
    }
}