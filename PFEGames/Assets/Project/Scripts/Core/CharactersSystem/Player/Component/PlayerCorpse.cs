using System.Collections.Generic;
using Goblfin.CharactersSystem.Player;
using Goblfin.CharactersSystem.Player.Component;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Goblfin.Player.Component
{
    public class PlayerCorpse : MonoBehaviour, IDie
    {
        [Header("Os racine")]
        [SerializeField, Tooltip("Rigidbody racine du ragdoll (spine). Rempli par le bouton de configuration, ou auto-détecté si vide.")]
        private Rigidbody hips;

        [Header("Porté au-dessus de la tête")]
        [SerializeField, Tooltip("Hauteur du corps au-dessus des mains.")]
        private float carryHeight = 0.1f;
        [SerializeField, Tooltip("Décale le corps sur le côté pour le centrer.")]
        private float carrySideShift = 0.15f;
        [SerializeField, Tooltip("Correction d'orientation du corps porté (à régler en Play, puis recopier ici).")]
        private Vector3 carryRotationOffset = Vector3.zero;
        [SerializeField, Min(0.01f)]
        private float liftDuration = 0.4f;
        [SerializeField]
        private float maxThrowSpeed = 5f;

        [Header("Stabilité physique")]
        [SerializeField, Min(0f)] private float linearDamping = 0.5f;
        [SerializeField, Min(0f)] private float angularDamping = 5f;
        [SerializeField, Min(0.1f)] private float maxDepenetrationVelocity = 1f;

        [Header("Debug")]
        [SerializeField] private bool logMissingBones = true;

        public float MaxThrowSpeed => maxThrowSpeed;

        private Rigidbody[] bones;
        private Collider[] boneColliders;
        private bool isHeld;
        private CarryArms carrier;
        private float liftTimer;
        private Vector3 groundPosition;
        private Quaternion groundRotation;

        private void Awake()
        {
            bones = GetComponentsInChildren<Rigidbody>();
            boneColliders = GetComponentsInChildren<Collider>();

            if (hips == null) hips = FindRootBody();
            if (hips == null)
            {
                Debug.LogError("PlayerCorpse : aucun Rigidbody racine trouvé, utilise le bouton de configuration ou assigne 'Hips'.", this);
                enabled = false;
                return;
            }

            foreach (Animator anim in GetComponentsInChildren<Animator>())
                anim.enabled = false;

            foreach (RigBuilder rigBuilder in GetComponentsInChildren<RigBuilder>())
                rigBuilder.enabled = false;

            for (int i = 0; i < boneColliders.Length; i++)
                for (int j = i + 1; j < boneColliders.Length; j++)
                    Physics.IgnoreCollision(boneColliders[i], boneColliders[j], true);
        }

        private void Start()
        {
            // Cadavre posé dans la scène (jamais passé par CopyPose) et pas porté : on active la physique.
            if (hips.GetComponentInParent<CarryArms>() == null)
                ReleaseAllBodies();
        }

        private Rigidbody FindRootBody()
        {
            foreach (Rigidbody rb in bones)
            {
                Transform parent = rb.transform.parent;
                if (parent == null || parent.GetComponentInParent<Rigidbody>() == null)
                    return rb;
            }
            return null;
        }

        private void ConfigureBody(Rigidbody bone)
        {
            bone.linearDamping = linearDamping;
            bone.angularDamping = angularDamping;
            bone.maxDepenetrationVelocity = maxDepenetrationVelocity;
            bone.solverIterations = 20;
            bone.solverVelocityIterations = 10;
            bone.sleepThreshold = 0.005f;
        }

        private void ReleaseAllBodies()
        {
            isHeld = false;

            foreach (Rigidbody bone in bones)
            {
                bone.isKinematic = false;
                bone.linearVelocity = Vector3.zero;
                bone.angularVelocity = Vector3.zero;
                ConfigureBody(bone);
                bone.WakeUp();
            }

            foreach (Collider boneCollider in boneColliders)
                boneCollider.enabled = true;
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

                if (!sourceTransforms.TryGetValue(t.name, out Transform source))
                {
                    if (logMissingBones)
                        Debug.LogWarning($"PlayerCorpse.CopyPose : pas d'os '{t.name}' sur le joueur.", this);
                    continue;
                }

                t.localPosition = source.localPosition;
                t.localRotation = source.localRotation;
            }

            foreach (Rigidbody bone in bones)
            {
                bone.isKinematic = false;
                bone.linearVelocity = Vector3.zero;
                bone.angularVelocity = Vector3.zero;

                // La masse est gérée par le bouton de configuration : on ne la copie plus du joueur
                // (des masses très différentes entre os font trembler les joints).
                ConfigureBody(bone);
                bone.WakeUp();
            }

            foreach (Collider boneCollider in boneColliders)
                boneCollider.enabled = true;

            Physics.SyncTransforms();
        }

        private void LateUpdate()
        {
            if (hips == null) return;

            if (!hips.isKinematic)
            {
                carrier = null;
                liftTimer = 0f;
                groundPosition = hips.transform.position;
                groundRotation = hips.transform.rotation;
                return;
            }

            if (carrier == null) carrier = hips.GetComponentInParent<CarryArms>();
            if (carrier == null) return;

            Vector3 position = carrier.HandsCenter + Vector3.up * carryHeight - carrier.Right * carrySideShift;
            Quaternion rotation = Quaternion.LookRotation(Vector3.down, carrier.Right)
                                  * Quaternion.Euler(carryRotationOffset);

            liftTimer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, liftTimer / liftDuration);
            hips.transform.SetPositionAndRotation(Vector3.Lerp(groundPosition, position, t),
                                                  Quaternion.Slerp(groundRotation, rotation, t));
        }

        private void FixedUpdate()
        {
            if (hips == null) return;
            if (hips.isKinematic == isHeld) return;
            isHeld = hips.isKinematic;

            // Vitesse héritée limitée : évite que les joints explosent au relâchement.
            Vector3 inheritedVelocity = Vector3.ClampMagnitude(hips.linearVelocity, maxThrowSpeed);

            foreach (Rigidbody bone in bones)
            {
                if (bone == hips) continue;
                bone.isKinematic = isHeld;

                if (!isHeld)
                {
                    bone.linearVelocity = inheritedVelocity;
                    bone.angularVelocity = Vector3.zero;
                }
            }
        }

        [ContextMenu("Log des os (diagnostic)")]
        private void LogBones()
        {
            foreach (Rigidbody bone in GetComponentsInChildren<Rigidbody>())
            {
                CharacterJoint joint = bone.GetComponent<CharacterJoint>();
                string connected = joint != null && joint.connectedBody != null ? joint.connectedBody.name : "AUCUN";
                Debug.Log($"{bone.name} | masse {bone.mass} | kinematic {bone.isKinematic} | vitesse {bone.linearVelocity.magnitude:F2} | joint -> {connected}", bone);
            }
        }
    }
}