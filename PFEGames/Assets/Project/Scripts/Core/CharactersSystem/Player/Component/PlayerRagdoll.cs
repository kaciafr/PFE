using System.Collections.Generic;
using Goblfin.Player;
using Goblfin.Player.Component;
using Goblfin.RagdollSystem;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Goblfin.CharactersSystem.Player.Component
{
    public class PlayerRagdoll : RagDoll
    {
        [Header("Cadavre")]
        [SerializeField] private PlayerCorpse corpsePrefab;
        [SerializeField, Min(1), Tooltip("Nombre max de cadavres dans la scène, le plus vieux retourne au pool.")]
        private int maxCorpses = 5;

        [Header("Stabilité physique")]
        [SerializeField, Min(0.1f), Tooltip("Vitesse max d'éjection de deux colliders qui se chevauchent. Plus bas = moins d'explosion.")]
        private float maxDepenetrationVelocity = 2f;
        [SerializeField, Min(0f), Tooltip("Vitesse max donnée aux os à la mort.")]
        private float maxDeathVelocity = 8f;
        [SerializeField, Min(0f)] private float linearDamping = 0.5f;
        [SerializeField, Min(0f), Tooltip("Le plus important pour calmer la tête.")]
        private float angularDamping = 5f;
        [SerializeField, Tooltip("Les os du ragdoll ne se collisionnent pas entre eux (supprime les vibrations).")]
        private bool ignoreSelfCollisions = true;
        [SerializeField, Tooltip("Les os ignorent les autres colliders du joueur (hurtbox, détection du sol...).")]
        private bool ignoreOtherPlayerColliders = true;

        private readonly Queue<PlayerCorpse> corpses = new();

        private Animator animator;
        private bool isDead;
        private float deathPush;
        private Rigidbody playerBody;
        private Collider playerCollider;
        private readonly List<Rigidbody> bones = new();
        private readonly List<Collider> boneColliders = new();
        private RigBuilder[] rigBuilders;

        private Transform[] skeleton;
        private Vector3[] skeletonPositions;
        private Quaternion[] skeletonRotations;

        private void Awake()
        {
            PlayerManager player = GetComponentInParent<PlayerManager>();
            playerBody = player.GetComponent<Rigidbody>();
            playerCollider = player.GetComponent<Collider>();
            animator = FindCharacterAnimator(player.transform);
            deathPush = player.Settings.Death.DeathPush;

            if (animator == null) return;

            rigBuilders = animator.GetComponentsInChildren<RigBuilder>(true);

            foreach (Rigidbody body in animator.GetComponentsInChildren<Rigidbody>())
            {
                if (body == playerBody) continue;

                bones.Add(body);
                boneColliders.AddRange(body.GetComponents<Collider>());

                body.maxDepenetrationVelocity = maxDepenetrationVelocity;
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
                body.linearDamping = linearDamping;
                body.angularDamping = angularDamping;
                body.maxAngularVelocity = 7f;
                body.solverIterations = 20;
                body.solverVelocityIterations = 10;
                body.sleepThreshold = 0.005f;
            }

            if (ignoreSelfCollisions)
                IgnoreSelfCollisions();

            if (ignoreOtherPlayerColliders)
                IgnoreOtherPlayerColliders(player.transform);

            SetBonesPhysics(false);
            SaveSkeletonPose();
        }

        private void IgnoreSelfCollisions()
        {
            for (int i = 0; i < boneColliders.Count; i++)
                for (int j = i + 1; j < boneColliders.Count; j++)
                    Physics.IgnoreCollision(boneColliders[i], boneColliders[j], true);
        }

        private void IgnoreOtherPlayerColliders(Transform playerRoot)
        {
            foreach (Collider other in playerRoot.GetComponentsInChildren<Collider>(true))
            {
                if (boneColliders.Contains(other)) continue;

                foreach (Collider boneCollider in boneColliders)
                    Physics.IgnoreCollision(boneCollider, other, true);
            }
        }

        private void SaveSkeletonPose()
        {
            if (animator == null) return;

            skeleton = animator.GetComponentsInChildren<Transform>();
            skeletonPositions = new Vector3[skeleton.Length];
            skeletonRotations = new Quaternion[skeleton.Length];

            for (int i = 0; i < skeleton.Length; i++)
            {
                skeletonPositions[i] = skeleton[i].localPosition;
                skeletonRotations[i] = skeleton[i].localRotation;
            }
        }

        private void RestoreSkeletonPose()
        {
            if (skeleton == null) return;

            for (int i = 1; i < skeleton.Length; i++)
            {
                if (skeleton[i] == null) continue;
                skeleton[i].localPosition = skeletonPositions[i];
                skeleton[i].localRotation = skeletonRotations[i];
            }
        }

        private void OnEnable() => OnRagdoll += BecomeRagdoll;
        private void OnDisable() => OnRagdoll -= BecomeRagdoll;

        public void Kill()
        {
            if (animator == null) return;

            Ragdool(animator);
        }

        private void BecomeRagdoll()
        {
            isDead = true;
            Vector3 velocity = playerBody.linearVelocity - animator.transform.forward * deathPush;
            velocity = Vector3.ClampMagnitude(velocity, maxDeathVelocity);

            playerBody.linearVelocity = Vector3.zero;
            playerBody.angularVelocity = Vector3.zero;
            playerBody.isKinematic = true;
            if (playerCollider != null) playerCollider.enabled = false;

            animator.enabled = false;
            SetRigBuilders(false);

            SetBonesPhysics(true);

            foreach (Rigidbody bone in bones)
            {
                bone.linearVelocity = velocity;
                bone.angularVelocity = Vector3.zero;
            }
        }

        private void SetRigBuilders(bool enabled)
        {
            if (rigBuilders == null) return;

            foreach (RigBuilder rigBuilder in rigBuilders)
                if (rigBuilder != null) rigBuilder.enabled = enabled;
        }

        private void SetBonesPhysics(bool enabled)
        {
            foreach (Rigidbody bone in bones)
            {
                if (!enabled && !bone.isKinematic)
                {
                    bone.linearVelocity = Vector3.zero;
                    bone.angularVelocity = Vector3.zero;
                }

                bone.isKinematic = !enabled;
            }

            foreach (Collider boneCollider in boneColliders)
                boneCollider.enabled = enabled;
        }

        private static Animator FindCharacterAnimator(Transform root)
        {
            foreach (Animator candidate in root.GetComponentsInChildren<Animator>())
            {
                if (candidate.avatar != null) return candidate;
            }

            return null;
        }

        private void LeaveCorpse()
        {
            if (corpsePrefab == null) return;

            if (corpses.Count >= maxCorpses)
                PrefabPool.Release(corpses.Dequeue().gameObject);

            Transform playerRoot = animator.transform.parent;
            GameObject corpseObject = PrefabPool.Get(corpsePrefab.gameObject, playerRoot.position, playerRoot.rotation);
            PlayerCorpse corpse = corpseObject.GetComponent<PlayerCorpse>();
            corpse.CopyPose(animator.transform);
            corpse.IgnoreCollisionWith(playerCollider);
            corpses.Enqueue(corpse);
        }

        public void Revive()
        {
            if (!isDead) return;
            isDead = false;

            LeaveCorpse();

            SetBonesPhysics(false);
            RestoreSkeletonPose();
            playerBody.isKinematic = false;
            if (playerCollider != null) playerCollider.enabled = true;

            animator.enabled = true;
            SetRigBuilders(true);
            WakeUp(animator);
        }
    }
}