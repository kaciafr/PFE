using System.Collections.Generic;
using Goblfin.CharactersSystem.Player;
using Goblfin.CharactersSystem.Player.Component;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Goblfin.Player.Component
{
    public class PlayerCorpse : MonoBehaviour, IDie
    {
        [Header("Porté au-dessus de la tête")]
        [SerializeField, Tooltip("Hauteur du corps au-dessus des mains.")]
        private float carryHeight = 0.1f;
        [SerializeField, Tooltip("Décale le corps sur le côté pour le centrer (les hanches ne sont pas au milieu du corps).")]
        private float carrySideShift = 0.15f;
        [SerializeField]
        private float maxThrowSpeed = 5f;

        [Header("Stabilité physique")]
        [SerializeField, Min(0f)] private float linearDamping = 0.5f;
        [SerializeField, Min(0f)] private float angularDamping = 5f;
        [SerializeField, Min(0.1f)] private float maxDepenetrationVelocity = 1f;

        public float MaxThrowSpeed => maxThrowSpeed;

        private Rigidbody[] bones;
        private Collider[] boneColliders;
        private bool isHeld;
        private CarryArms carrier;

        private void Awake()
        {
            bones = GetComponentsInChildren<Rigidbody>();
            boneColliders = GetComponentsInChildren<Collider>();

            foreach (Animator anim in GetComponentsInChildren<Animator>())
                anim.enabled = false;

            foreach (RigBuilder rigBuilder in GetComponentsInChildren<RigBuilder>())
                rigBuilder.enabled = false;

            for (int i = 0; i < boneColliders.Length; i++)
                for (int j = i + 1; j < boneColliders.Length; j++)
                    Physics.IgnoreCollision(boneColliders[i], boneColliders[j], true);
        }

        public void IgnoreCollisionWith(Collider other)
        {
            if (other == null) return;

            foreach (Collider boneCollider in boneColliders)
                Physics.IgnoreCollision(boneCollider, other, true);
        }

        public void CopyPose(Transform playerSkeleton)
        {
            isHeld = false;

            foreach (Animator anim in GetComponentsInChildren<Animator>())
                anim.enabled = false;

            Dictionary<string, Transform> sourceTransforms = new();
            foreach (Transform t in playerSkeleton.GetComponentsInChildren<Transform>())
                sourceTransforms.TryAdd(t.name, t);

            Dictionary<string, Rigidbody> sourceBodies = new();
            foreach (Rigidbody rb in playerSkeleton.GetComponentsInChildren<Rigidbody>())
                sourceBodies.TryAdd(rb.name, rb);

            foreach (Transform t in GetComponentsInChildren<Transform>())
            {
                if (t == transform) continue;
                if (!sourceTransforms.TryGetValue(t.name, out Transform source)) continue;

                t.localPosition = source.localPosition;
                t.localRotation = source.localRotation;
            }

            foreach (Rigidbody bone in bones)
            {
                bone.isKinematic = false;
                bone.linearVelocity = Vector3.zero;
                bone.angularVelocity = Vector3.zero;

                if (sourceBodies.TryGetValue(bone.name, out Rigidbody sourceBody))
                    bone.mass = sourceBody.mass;

                bone.solverIterations = 20;
                bone.solverVelocityIterations = 10;
                bone.linearDamping = linearDamping;
                bone.angularDamping = angularDamping;
                bone.maxDepenetrationVelocity = maxDepenetrationVelocity;
                bone.sleepThreshold = 0.005f;
                bone.WakeUp();         }

            foreach (Collider boneCollider in boneColliders)
                boneCollider.enabled = true;

            Physics.SyncTransforms();
        }

        private void LateUpdate()
        {
            Rigidbody hips = bones[0];
            if (!hips.isKinematic)
            {
                carrier = null;
                return;
            }

            if (carrier == null) carrier = hips.GetComponentInParent<CarryArms>();
            if (carrier == null) return;

            Vector3 position = carrier.HandsCenter + Vector3.up * carryHeight - carrier.Right * carrySideShift;
            Quaternion rotation = Quaternion.LookRotation(Vector3.down, carrier.Right);
            hips.transform.SetPositionAndRotation(position, rotation);
        }

        private void FixedUpdate()
        {
            Rigidbody hips = bones[0];
            if (hips.isKinematic == isHeld) return;
            isHeld = hips.isKinematic;

            foreach (Rigidbody bone in bones)
            {
                if (bone == hips) continue;
                bone.isKinematic = isHeld;

                if (!isHeld) bone.linearVelocity = hips.linearVelocity;
            }
        }
    }
}