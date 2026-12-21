using UnityEngine;

public class FireSettings : MonoBehaviour
{
    [SerializeField, Range(0.1f, 3f)]
    private float animationSpeed = 1f;

    private void Start()
    {
        Animator anim = GetComponentInChildren<Animator>();

        if (anim != null)
        {
            anim.speed = animationSpeed;
        }
    }
}