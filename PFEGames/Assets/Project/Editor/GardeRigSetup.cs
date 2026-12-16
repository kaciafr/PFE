using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class GardeRigSetup
{
    private const string ModelPath = "Assets/Project/Prefabs/Characters/garde_rig.fbx";

    private static readonly (string human, string bone)[] Map =
    {
        ("Hips", "DEF-spine"),
        ("Spine", "DEF-spine.001"),
        ("Chest", "DEF-spine.002"),
        ("UpperChest", "DEF-spine.003"),
        ("Neck", "DEF-spine.004"),
        ("Head", "DEF-spine.006"),

        ("LeftShoulder", "DEF-shoulder.L"),
        ("LeftUpperArm", "DEF-upper_arm.L"),
        ("LeftLowerArm", "DEF-forearm.L"),
        ("LeftHand", "DEF-hand.L"),
        ("RightShoulder", "DEF-shoulder.R"),
        ("RightUpperArm", "DEF-upper_arm.R"),
        ("RightLowerArm", "DEF-forearm.R"),
        ("RightHand", "DEF-hand.R"),

        ("LeftUpperLeg", "DEF-thigh.L"),
        ("LeftLowerLeg", "DEF-shin.L"),
        ("LeftFoot", "DEF-foot.L"),
        ("LeftToes", "DEF-toe.L"),
        ("RightUpperLeg", "DEF-thigh.R"),
        ("RightLowerLeg", "DEF-shin.R"),
        ("RightFoot", "DEF-foot.R"),
        ("RightToes", "DEF-toe.R"),

        ("Left Thumb Proximal", "DEF-thumb.01.L"),
        ("Left Thumb Intermediate", "DEF-thumb.02.L"),
        ("Left Thumb Distal", "DEF-thumb.03.L"),
        ("Left Index Proximal", "DEF-f_index.01.L"),
        ("Left Index Intermediate", "DEF-f_index.02.L"),
        ("Left Index Distal", "DEF-f_index.03.L"),
        ("Left Middle Proximal", "DEF-f_middle.01.L"),
        ("Left Middle Intermediate", "DEF-f_middle.02.L"),
        ("Left Middle Distal", "DEF-f_middle.03.L"),
        ("Left Ring Proximal", "DEF-f_ring.01.L"),
        ("Left Ring Intermediate", "DEF-f_ring.02.L"),
        ("Left Ring Distal", "DEF-f_ring.03.L"),
        ("Left Little Proximal", "DEF-f_pinky.01.L"),
        ("Left Little Intermediate", "DEF-f_pinky.02.L"),
        ("Left Little Distal", "DEF-f_pinky.03.L"),

        ("Right Thumb Proximal", "DEF-thumb.01.R"),
        ("Right Thumb Intermediate", "DEF-thumb.02.R"),
        ("Right Thumb Distal", "DEF-thumb.03.R"),
        ("Right Index Proximal", "DEF-f_index.01.R"),
        ("Right Index Intermediate", "DEF-f_index.02.R"),
        ("Right Index Distal", "DEF-f_index.03.R"),
        ("Right Middle Proximal", "DEF-f_middle.01.R"),
        ("Right Middle Intermediate", "DEF-f_middle.02.R"),
        ("Right Middle Distal", "DEF-f_middle.03.R"),
        ("Right Ring Proximal", "DEF-f_ring.01.R"),
        ("Right Ring Intermediate", "DEF-f_ring.02.R"),
        ("Right Ring Distal", "DEF-f_ring.03.R"),
        ("Right Little Proximal", "DEF-f_pinky.01.R"),
        ("Right Little Intermediate", "DEF-f_pinky.02.R"),
        ("Right Little Distal", "DEF-f_pinky.03.R"),
    };

    [MenuItem("Tools/Goblfin/Configurer avatar garde_rig")]
    private static void Run()
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (importer == null || model == null)
        {
            Debug.LogError($"Modèle introuvable : {ModelPath}");
            return;
        }

        Transform[] all = model.GetComponentsInChildren<Transform>(true);
        var byName = new Dictionary<string, Transform>();
        foreach (Transform t in all) byName.TryAdd(t.name, t);

        var human = new List<HumanBone>();
        var mapped = new Dictionary<string, Transform>();
        foreach (var (humanName, boneName) in Map)
        {
            if (!byName.TryGetValue(boneName, out Transform bone))
            {
                Debug.LogWarning($"[Avatar] Os absent, ignoré : {humanName} -> {boneName}");
                continue;
            }

            var hb = new HumanBone { humanName = humanName, boneName = boneName };
            hb.limit.useDefaultValues = true;
            human.Add(hb);
            mapped[humanName] = bone;
        }

        CheckParent(mapped, "Spine", "Hips");
        CheckParent(mapped, "Chest", "Spine");
        CheckParent(mapped, "UpperChest", "Chest");
        CheckParent(mapped, "Neck", "UpperChest");
        CheckParent(mapped, "Head", "Neck");
        CheckParent(mapped, "LeftShoulder", "UpperChest");
        CheckParent(mapped, "RightShoulder", "UpperChest");
        CheckParent(mapped, "LeftUpperArm", "LeftShoulder");
        CheckParent(mapped, "RightUpperArm", "RightShoulder");
        CheckParent(mapped, "LeftLowerArm", "LeftUpperArm");
        CheckParent(mapped, "RightLowerArm", "RightUpperArm");
        CheckParent(mapped, "LeftHand", "LeftLowerArm");
        CheckParent(mapped, "RightHand", "RightLowerArm");
        CheckParent(mapped, "LeftUpperLeg", "Hips");
        CheckParent(mapped, "RightUpperLeg", "Hips");
        CheckParent(mapped, "LeftLowerLeg", "LeftUpperLeg");
        CheckParent(mapped, "RightLowerLeg", "RightUpperLeg");
        CheckParent(mapped, "LeftFoot", "LeftLowerLeg");
        CheckParent(mapped, "RightFoot", "RightLowerLeg");

        var skeleton = all.Select(t => new SkeletonBone
        {
            name = t.name,
            position = t.localPosition,
            rotation = t.localRotation,
            scale = t.localScale
        }).ToArray();

        HumanDescription description = importer.humanDescription;
        description.human = human.ToArray();
        description.skeleton = skeleton;

        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.humanDescription = description;
        importer.SaveAndReimport();

        Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Avatar>().FirstOrDefault();
        if (avatar != null && avatar.isValid && avatar.isHuman)
            Debug.Log($"[Avatar] OK : avatar Humanoid valide ({human.Count} os branchés).");
        else
            Debug.LogError("[Avatar] Avatar invalide. Regarde les avertissements au-dessus : un os DEF n'est pas enfant de son parent attendu.");
    }

    private static void CheckParent(Dictionary<string, Transform> mapped, string child, string parent)
    {
        if (!mapped.TryGetValue(child, out Transform c) || !mapped.TryGetValue(parent, out Transform p)) return;
        if (!c.IsChildOf(p))
            Debug.LogWarning($"[Avatar] {child} ({c.name}) n'est pas enfant de {parent} ({p.name}). Parent réel : {(c.parent != null ? c.parent.name : "aucun")}");
    }
}
