#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class GobelinModelSwapper
{
    private const string OldModelPath = "Assets/Project/Art/Model/Gobelin/Gobelin.fbx";
    private const string NewModelPath = "Assets/Project/Art/Model/Gobelin/Gobelin_v2.fbx";

    private static readonly string[] PrefabPaths =
    {
        "Assets/Project/Prefabs/Characters/PlayerGobelintest 1.prefab",
        "Assets/Project/Prefabs/Characters/PlayerCorpseGobelin.prefab",
    };

    // Anciens objets du prefab
    private const string OldBody = "polySurface2";
    private const string OldPants = "polySurface2.001";
    private const string OldEyes = "polySurface2.003";
    private const string OldMouth = "erasebg-transformed";

    // Nouveaux objets du FBX
    private const string NewBody = "polySurface1";
    private const string NewPantsMaterial = "Material.002";
    private static readonly string[] NewEyes = { "polySurface1.002", "polySurface1.003" };
    private const string NewMouth = "polySurface1.004";

    [MenuItem("Tools/Gobelin/Remplacer le modèle par Gobelin_v2")]
    private static void Run()
    {
        if (!EditorUtility.DisplayDialog("Remplacer le modèle du gobelin",
                "Les prefabs PlayerGobelintest 1 et PlayerCorpseGobelin vont utiliser Gobelin_v2.\n\n" +
                "Fais un commit avant, pour pouvoir revenir en arrière.", "Remplacer", "Annuler"))
            return;

        // 1. Importer Gobelin_v2 en Humanoid, comme l'ancien
        Avatar newAvatar = SetupImporter();

        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(NewModelPath);
        if (model == null)
        {
            Debug.LogError("Gobelin_v2.fbx introuvable : " + NewModelPath);
            return;
        }

        foreach (string path in PrefabPaths)
            SwapInPrefab(path, model, newAvatar);

        AssetDatabase.SaveAssets();
    }

    private static Avatar SetupImporter()
    {
        var oldImporter = (ModelImporter)AssetImporter.GetAtPath(OldModelPath);
        var newImporter = (ModelImporter)AssetImporter.GetAtPath(NewModelPath);

        newImporter.globalScale = oldImporter.globalScale;
        newImporter.useFileScale = oldImporter.useFileScale;
        newImporter.materialImportMode = oldImporter.materialImportMode;
        newImporter.importAnimation = false;
        newImporter.animationType = ModelImporterAnimationType.Human;
        newImporter.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        newImporter.SaveAndReimport();

        Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(NewModelPath).OfType<Avatar>().FirstOrDefault();
        if (avatar == null || !avatar.isValid || !avatar.isHuman)
        {
            Debug.LogWarning("Avatar Humanoid de Gobelin_v2 invalide : l'ancien avatar est gardé. " +
                             "Ouvre Gobelin_v2 > Rig > Configure pour corriger le mapping, puis relance l'outil.");
            return null;
        }
        return avatar;
    }

    private static void SwapInPrefab(string path, GameObject model, Avatar newAvatar)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Transform prefabArmature = FindDeep(root.transform, "metarig");
            Transform modelArmature = FindDeep(model.transform, "metarig");
            if (prefabArmature == null || modelArmature == null)
            {
                Debug.LogError($"[{root.name}] Squelette 'metarig' introuvable, rien n'est modifié.");
                return;
            }

            Dictionary<string, Transform> bones = MapByName(prefabArmature);

            // 2. Lire les matériaux actuels avant de toucher à quoi que ce soit
            Transform bodyTransform = FindDeep(root.transform, OldBody);
            SkinnedMeshRenderer body = null;
            if (bodyTransform == null || !bodyTransform.TryGetComponent(out body))
            {
                Debug.LogError($"[{root.name}] Corps '{OldBody}' introuvable, rien n'est modifié.");
                return;
            }
            Material skinMat = body.sharedMaterials[0];
            Material pantsMat = GetMaterial(root.transform, OldPants) ?? skinMat;
            Material eyesMat = GetMaterial(root.transform, OldEyes);
            Material mouthMat = GetMaterial(root.transform, OldMouth);

            // 3. Mettre les os du prefab dans la nouvelle pose de repos (mêmes objets, donc ragdoll et scripts gardés)
            int movedBones = 0;
            foreach (Transform src in modelArmature.GetComponentsInChildren<Transform>(true))
            {
                if (src == modelArmature || IsMesh(src)) continue;
                if (!bones.TryGetValue(src.name, out Transform dst)) continue;
                dst.localPosition = src.localPosition;
                dst.localRotation = src.localRotation;
                dst.localScale = src.localScale;
                movedBones++;
            }

            // 4. Brancher le nouveau corps sur le même SkinnedMeshRenderer (ShaderController garde sa référence)
            Transform newBodyTransform = FindDeep(model.transform, NewBody);
            SkinnedMeshRenderer newBody = null;
            if (newBodyTransform == null || !newBodyTransform.TryGetComponent(out newBody))
            {
                Debug.LogError($"[{root.name}] '{NewBody}' introuvable dans Gobelin_v2, rien n'est modifié.");
                return;
            }
            var newBones = new Transform[newBody.bones.Length];
            for (int i = 0; i < newBody.bones.Length; i++)
            {
                if (!bones.TryGetValue(newBody.bones[i].name, out newBones[i]))
                {
                    Debug.LogError($"[{root.name}] Os '{newBody.bones[i].name}' absent du prefab, corps non remplacé.");
                    return;
                }
            }

            var materials = new Material[newBody.sharedMaterials.Length];
            for (int i = 0; i < materials.Length; i++)
                materials[i] = newBody.sharedMaterials[i].name == NewPantsMaterial ? pantsMat : skinMat;

            body.sharedMesh = newBody.sharedMesh;
            body.bones = newBones;
            body.rootBone = bones[newBody.rootBone.name];
            body.localBounds = newBody.localBounds;
            body.sharedMaterials = materials;
            body.transform.localPosition = newBody.transform.localPosition;
            body.transform.localRotation = newBody.transform.localRotation;
            body.transform.localScale = newBody.transform.localScale;

            if (materials[0] != skinMat)
                Debug.LogWarning($"[{root.name}] La peau n'est pas le 1er matériau : ShaderController risque de mal colorer.");

            // 5. Ajouter les nouveaux yeux et la nouvelle bouche sur l'os de la tête
            foreach (string eye in NewEyes)
                AddPart(root.transform, model.transform, bones, eye, eyesMat, body.gameObject.layer);
            AddPart(root.transform, model.transform, bones, NewMouth, mouthMat, body.gameObject.layer);

            // 6. Désactiver les anciennes pièces (pas supprimées, pour pouvoir revenir en arrière)
            SetActive(root.transform, OldPants, false);
            SetActive(root.transform, OldEyes, false);
            SetActive(root.transform, OldMouth, false);

            // 7. Nouvel avatar Humanoid
            Animator animator = root.GetComponentInChildren<Animator>(true);
            if (animator != null && newAvatar != null)
                animator.avatar = newAvatar;

            // 8. Recaler les joints du ragdoll qui ne calculent pas leur ancre tout seuls
            foreach (Joint joint in root.GetComponentsInChildren<Joint>(true))
            {
                if (joint.autoConfigureConnectedAnchor || joint.connectedBody == null) continue;
                if (!bones.ContainsKey(joint.connectedBody.name)) continue;
                joint.connectedAnchor = joint.connectedBody.transform.InverseTransformPoint(
                    joint.transform.TransformPoint(joint.anchor));
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Debug.Log($"[{root.name}] OK : {movedBones} os recalés, corps + pantalon remplacés, yeux et bouche ajoutés, " +
                      $"avatar {(animator != null && newAvatar != null ? "mis à jour" : "inchangé")}.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void AddPart(Transform root, Transform model, Dictionary<string, Transform> bones,
                                string name, Material material, int layer)
    {
        Transform src = FindDeep(model, name);
        if (src == null || src.parent == null || !bones.TryGetValue(src.parent.name, out Transform parent))
        {
            Debug.LogWarning($"[{root.name}] '{name}' ou son os parent introuvable, ignoré.");
            return;
        }

        Mesh mesh = null;
        if (src.TryGetComponent(out MeshFilter srcFilter)) mesh = srcFilter.sharedMesh;
        else if (src.TryGetComponent(out SkinnedMeshRenderer srcSkin)) mesh = srcSkin.sharedMesh;
        if (mesh == null)
        {
            Debug.LogWarning($"[{root.name}] '{name}' n'a pas de mesh, ignoré.");
            return;
        }

        Transform dst = FindDeep(root, name);
        if (dst == null)
        {
            dst = new GameObject(name).transform;
            dst.SetParent(parent, false);
        }
        dst.gameObject.layer = layer;
        dst.localPosition = src.localPosition;
        dst.localRotation = src.localRotation;
        dst.localScale = src.localScale;

        if (!dst.TryGetComponent(out MeshFilter filter)) filter = dst.gameObject.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        if (!dst.TryGetComponent(out MeshRenderer renderer)) renderer = dst.gameObject.AddComponent<MeshRenderer>();
        if (material != null) renderer.sharedMaterial = material;
    }

    private static Dictionary<string, Transform> MapByName(Transform armature)
    {
        var map = new Dictionary<string, Transform>();
        foreach (Transform t in armature.GetComponentsInChildren<Transform>(true))
            map.TryAdd(t.name, t);
        return map;
    }

    private static Material GetMaterial(Transform root, string name)
    {
        Transform t = FindDeep(root, name);
        return t != null && t.TryGetComponent(out Renderer r) ? r.sharedMaterial : null;
    }

    private static void SetActive(Transform root, string name, bool active)
    {
        Transform t = FindDeep(root, name);
        if (t != null) t.gameObject.SetActive(active);
    }

    private static bool IsMesh(Transform t) =>
        t.GetComponent<MeshFilter>() != null || t.GetComponent<SkinnedMeshRenderer>() != null;

    private static Transform FindDeep(Transform parent, string name)
    {
        if (parent.name == name) return parent;
        foreach (Transform child in parent)
        {
            Transform found = FindDeep(child, name);
            if (found != null) return found;
        }
        return null;
    }
}
#endif
