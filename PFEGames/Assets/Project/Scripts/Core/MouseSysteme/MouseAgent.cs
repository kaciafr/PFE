using UnityEngine;

namespace Goblfin
{
    public enum MouseState
    {
        Patrol,
        Attacking,
        Cheese,
    }
    public struct MouseAgent
    {
        public MouseState mouseState;
        public Transform mouseTransform;
        public MousePoint currentMousePoint;
        public MousePoint targetMousePoint;
        public float speed;
        public float waitTimer;
    }
}