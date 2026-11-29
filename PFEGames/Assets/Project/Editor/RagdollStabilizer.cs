#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class RagdollStabilizer
{
    private const float ContactDistance = 5f;

    [MenuItem("Tools/Ragdoll/Stabiliser les joints (objet sélectionné)")]
    private static void Stabilize()
    {
        GameObject root = Selection.activeGameObject;
        if (root == null)
        {
            Debug.LogWarning("Sélectionne d'abord le personnage (ou son os racine) dans la hiérarchie.");
            return;
        }

        int jointCount = 0;

        foreach (CharacterJoint joint in root.GetComponentsInChildren<CharacterJoint>(true))
        {
            Undo.RecordObject(joint, "Stabiliser joint");

            joint.enableProjection = true;
            joint.projectionDistance = 0.1f;
            joint.projectionAngle = 30f;

            joint.enablePreprocessing = true;
            joint.enableCollision = false;

            SoftJointLimitSpring twistSpring = joint.twistLimitSpring;
            twistSpring.spring = 0f;
            twistSpring.damper = 10f;
            joint.twistLimitSpring = twistSpring;

            SoftJointLimitSpring swingSpring = joint.swingLimitSpring;
            swingSpring.spring = 0f;
            swingSpring.damper = 10f;
            joint.swingLimitSpring = swingSpring;

            SoftJointLimit low = joint.lowTwistLimit;
            low.contactDistance = ContactDistance;
            joint.lowTwistLimit = low;

            SoftJointLimit high = joint.highTwistLimit;
            high.contactDistance = ContactDistance;
            joint.highTwistLimit = high;

            SoftJointLimit swing1 = joint.swing1Limit;
            swing1.contactDistance = ContactDistance;
            joint.swing1Limit = swing1;

            SoftJointLimit swing2 = joint.swing2Limit;
            swing2.contactDistance = ContactDistance;
            joint.swing2Limit = swing2;

            EditorUtility.SetDirty(joint);
            jointCount++;
        }

        int bodyCount = 0;

        foreach (Rigidbody body in root.GetComponentsInChildren<Rigidbody>(true))
        {
            if (body.GetComponent<CharacterJoint>() == null) continue;

            Undo.RecordObject(body, "Stabiliser rigidbody");

            body.linearDamping = 0.5f;
            body.angularDamping = 5f;
            body.maxAngularVelocity = 7f;
            body.solverIterations = 20;
            body.solverVelocityIterations = 10;
            body.sleepThreshold = 0.005f;            
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

            EditorUtility.SetDirty(body);
            bodyCount++;
        }

        Debug.Log($"Ragdoll stabilisé : {jointCount} joints et {bodyCount} rigidbodies modifiés.");
    }
}
#endif