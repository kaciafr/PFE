#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Goblfin.Player.Component.EditorTools
{
    /// <summary>
    /// Ajoute un bouton "Configurer le ragdoll" sur le PlayerCorpse.
    /// À placer dans un dossier nommé "Editor" (ex: Assets/Editor/PlayerCorpseEditor.cs).
    /// </summary>
    [CustomEditor(typeof(PlayerCorpse))]
    public class PlayerCorpseEditor : UnityEditor.Editor
    {
        // Réglages de la configuration automatique (conservés le temps de la session d'éditeur)
        private static float hipsMass = 4f;
        private static float torsoMass = 2.5f;
        private static float limbMass = 1.5f;
        private static float linearDamping = 0.5f;
        private static float angularDamping = 5f;
        private static float maxDepenetrationVelocity = 1f;
        private static float twistLimit = 25f;
        private static float swingLimit = 40f;
        private static bool resetJointLimits = false;
        private static bool foldout = true;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space(10);
            foldout = EditorGUILayout.Foldout(foldout, "Configuration automatique du ragdoll", true);
            if (!foldout) return;

            EditorGUI.indentLevel++;
            hipsMass = EditorGUILayout.FloatField("Masse racine (spine)", hipsMass);
            torsoMass = EditorGUILayout.FloatField("Masse os intermédiaires", torsoMass);
            limbMass = EditorGUILayout.FloatField("Masse extrémités", limbMass);
            linearDamping = EditorGUILayout.FloatField("Linear damping", linearDamping);
            angularDamping = EditorGUILayout.FloatField("Angular damping", angularDamping);
            maxDepenetrationVelocity = EditorGUILayout.FloatField("Max depenetration velocity", maxDepenetrationVelocity);
            resetJointLimits = EditorGUILayout.Toggle("Réinitialiser les limites des joints", resetJointLimits);
            if (resetJointLimits)
            {
                twistLimit = EditorGUILayout.FloatField("Limite twist (±)", twistLimit);
                swingLimit = EditorGUILayout.FloatField("Limite swing", swingLimit);
            }
            EditorGUI.indentLevel--;

            EditorGUILayout.Space(4);
            if (GUILayout.Button("Configurer le ragdoll", GUILayout.Height(30)))
            {
                foreach (Object t in targets)
                    ConfigureCorpse((PlayerCorpse)t);
            }

            EditorGUILayout.HelpBox(
                "Supprime les Rigidbody/joints parasites sur la racine, assigne 'Hips', relie chaque CharacterJoint " +
                "à son Rigidbody parent le plus proche, règle masses, damping et stabilité. Annulable avec Ctrl+Z. " +
                "Le résultat est détaillé dans la Console.",
                MessageType.Info);
        }

        [MenuItem("Tools/Goblfin/Configurer le ragdoll sélectionné")]
        private static void ConfigureSelected()
        {
            int count = 0;
            foreach (GameObject go in Selection.gameObjects)
            {
                PlayerCorpse corpse = go.GetComponent<PlayerCorpse>();
                if (corpse == null) continue;

                ConfigureCorpse(corpse);
                count++;
            }

            if (count == 0)
                Debug.LogWarning("Configurer le ragdoll : sélectionne un objet qui porte le composant PlayerCorpse.");
        }

        [MenuItem("Tools/Goblfin/Configurer le ragdoll sélectionné", true)]
        private static bool ConfigureSelectedValidate()
        {
            foreach (GameObject go in Selection.gameObjects)
                if (go.GetComponent<PlayerCorpse>() != null) return true;
            return false;
        }

        private static void ConfigureCorpse(PlayerCorpse corpse)
        {
            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Configurer le ragdoll");
            int undoGroup = Undo.GetCurrentGroup();

            StringBuilder report = new();
            int warnings = 0;
            GameObject root = corpse.gameObject;

            // 1. Rigidbody / joints sur la racine : interdits (ils casseraient la hiérarchie)
            Rigidbody rootBody = root.GetComponent<Rigidbody>();
            if (rootBody != null)
            {
                RemoveBodyAndJoints(rootBody);
                report.AppendLine("- Rigidbody supprimé sur la racine " + root.name);
            }

            Rigidbody[] bodies = root.GetComponentsInChildren<Rigidbody>(true);
            if (bodies.Length == 0)
            {
                Debug.LogError("Configurer le ragdoll : aucun Rigidbody trouvé dans " + root.name, corpse);
                return;
            }

            // 2. Trouver l'os racine (celui qui n'a aucun Rigidbody parent)
            List<Rigidbody> roots = new();
            foreach (Rigidbody rb in bodies)
            {
                Transform parent = rb.transform.parent;
                if (parent == null || parent.GetComponentInParent<Rigidbody>() == null)
                    roots.Add(rb);
            }

            Rigidbody hips = roots[0];
            if (roots.Count > 1)
            {
                warnings++;
                StringBuilder names = new();
                foreach (Rigidbody r in roots) names.Append(r.name).Append(", ");
                report.AppendLine($"! ATTENTION : {roots.Count} Rigidbody sans parent physique ({names}). Seul '{hips.name}' est gardé comme racine. " +
                                  "Les autres doivent être reliés à un parent ou supprimés.");
            }

            // 3. Assigner le champ hips
            SerializedObject so = new(corpse);
            SerializedProperty hipsProp = so.FindProperty("hips");
            hipsProp.objectReferenceValue = hips;
            so.ApplyModifiedProperties();
            report.AppendLine("- Hips assigné : " + hips.name);

            // 4. Configurer chaque os
            foreach (Rigidbody rb in bodies)
            {
                Undo.RecordObject(rb, "Configurer Rigidbody");

                bool isHips = rb == hips;
                bool hasChildBody = HasChildBody(rb);

                rb.isKinematic = false;
                rb.useGravity = true;
                rb.mass = isHips ? hipsMass : (hasChildBody ? torsoMass : limbMass);
                rb.linearDamping = linearDamping;
                rb.angularDamping = angularDamping;
                rb.maxDepenetrationVelocity = maxDepenetrationVelocity;
                rb.solverIterations = 20;
                rb.solverVelocityIterations = 10;
                rb.sleepThreshold = 0.005f;
                rb.interpolation = RigidbodyInterpolation.None;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

                if (rb.GetComponent<Collider>() == null)
                {
                    warnings++;
                    report.AppendLine($"! '{rb.name}' a un Rigidbody mais aucun Collider sur le même objet.");
                }

                if (isHips)
                {
                    // Un joint sur l'os racine l'accroche au monde : c'est une cause directe de vibration
                    foreach (Joint j in rb.GetComponents<Joint>())
                    {
                        Undo.DestroyObjectImmediate(j);
                        report.AppendLine($"- Joint supprimé sur la racine '{rb.name}' (il l'accrochait au monde).");
                    }
                    continue;
                }

                // 5. Joint relié au Rigidbody parent le plus proche
                Rigidbody parentBody = rb.transform.parent != null
                    ? rb.transform.parent.GetComponentInParent<Rigidbody>()
                    : null;

                if (parentBody == null)
                {
                    warnings++;
                    report.AppendLine($"! '{rb.name}' n'a pas de Rigidbody parent : joint ignoré.");
                    continue;
                }

                CharacterJoint joint = rb.GetComponent<CharacterJoint>();
                if (joint == null)
                {
                    joint = Undo.AddComponent<CharacterJoint>(rb.gameObject);
                    report.AppendLine($"- CharacterJoint ajouté sur '{rb.name}' -> '{parentBody.name}'");
                }
                else
                {
                    Undo.RecordObject(joint, "Configurer CharacterJoint");
                    if (joint.connectedBody != parentBody)
                        report.AppendLine($"- '{rb.name}' : joint relié à '{parentBody.name}' (avant : " +
                                          (joint.connectedBody != null ? joint.connectedBody.name : "AUCUN") + ")");
                }

                joint.connectedBody = parentBody;
                joint.autoConfigureConnectedAnchor = true;
                joint.enablePreprocessing = false;
                joint.enableProjection = true;
                joint.projectionDistance = 0.05f;
                joint.projectionAngle = 10f;

                bool limitsAreEmpty = Mathf.Approximately(joint.swing1Limit.limit, 0f) &&
                                      Mathf.Approximately(joint.highTwistLimit.limit, 0f);
                if (resetJointLimits || limitsAreEmpty)
                {
                    joint.lowTwistLimit = new SoftJointLimit { limit = -twistLimit };
                    joint.highTwistLimit = new SoftJointLimit { limit = twistLimit };
                    joint.swing1Limit = new SoftJointLimit { limit = swingLimit };
                    joint.swing2Limit = new SoftJointLimit { limit = swingLimit };
                }

                EditorUtility.SetDirty(joint);
            }

            // 6. Sauvegarde
            EditorUtility.SetDirty(corpse);
            foreach (Rigidbody rb in bodies)
                if (rb != null) EditorUtility.SetDirty(rb);

            Undo.CollapseUndoOperations(undoGroup);

            string title = warnings == 0
                ? $"Ragdoll configuré ({bodies.Length} os), aucun problème détecté."
                : $"Ragdoll configuré ({bodies.Length} os), {warnings} avertissement(s) à vérifier.";
            Debug.Log(title + "\n" + report, corpse);
        }

        private static bool HasChildBody(Rigidbody rb)
        {
            foreach (Rigidbody child in rb.GetComponentsInChildren<Rigidbody>(true))
                if (child != rb) return true;
            return false;
        }

        private static void RemoveBodyAndJoints(Rigidbody rb)
        {
            foreach (Joint j in rb.GetComponents<Joint>())
                Undo.DestroyObjectImmediate(j);
            Undo.DestroyObjectImmediate(rb);
        }
    }
}
#endif