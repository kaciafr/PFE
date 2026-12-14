using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ShadowZoneTool : EditorWindow
{
    const string DefaultMaterialPath = "Assets/Project/Art/Shaders/M_HidePlace.mat";

    public Material shadowMaterial;
    public Vector2 size = new Vector2(2f, 2f);
    public float depth = 1f;
    public bool alwaysOnFloor = true;

    [MenuItem("Tools/Ombre/Zone d'ombre")]
    static void Open()
    {
        ShadowZoneTool w = GetWindow<ShadowZoneTool>("Zone d'ombre");
        w.minSize = new Vector2(300f, 260f);
        w.Show();
    }

    void OnEnable()
    {
        // 1. On charge M_HidePlace par défaut
        if (shadowMaterial == null)
            shadowMaterial = AssetDatabase.LoadAssetAtPath<Material>(DefaultMaterialPath);
    }

    void OnGUI()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Nouvelle zone", EditorStyles.boldLabel);
        shadowMaterial = (Material)EditorGUILayout.ObjectField("Material", shadowMaterial, typeof(Material), false);
        size = EditorGUILayout.Vector2Field("Taille (largeur / longueur)", size);
        depth = EditorGUILayout.Slider("Profondeur", depth, 0.1f, 5f);
        alwaysOnFloor = EditorGUILayout.Toggle("Toujours au sol", alwaysOnFloor);

        EditorGUILayout.Space();
        if (GUILayout.Button("Créer là où je regarde (Scene)", GUILayout.Height(30f)))
            Create();

        DecalProjector selected = Selection.activeGameObject != null ? Selection.activeGameObject.GetComponent<DecalProjector>() : null;
        using (new EditorGUI.DisabledScope(selected == null))
        {
            if (GUILayout.Button("Ajuster la zone sélectionnée à l'espace"))
                FitToSpace(selected);
            if (GUILayout.Button("Inverser le sens du dégradé"))
            {
                Undo.RecordObject(selected.transform, "Inverser dégradé");
                selected.transform.Rotate(0f, 0f, 180f, Space.Self);
            }
        }

        // 2. Réglages du material (partagés par toutes les zones qui l'utilisent)
        if (shadowMaterial == null) return;
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Réglages de l'ombre (toutes les zones)", EditorStyles.boldLabel);
        if (GUILayout.Button("Preset : pénombre uniforme"))
            ApplyPenumbraPreset();
        DrawColor("_ShadowColor", "Couleur");
        DrawSlider("_Opacity", "Opacité", 0f, 1f);
        DrawSlider("_Softness", "Douceur des bords", 0f, 0.5f);
        DrawSlider("_DepthGradient", "Dégradé de profondeur", 0f, 1f);
    }

    void ApplyPenumbraPreset()
    {
        // 3. Pas de fondu, ombre moyenne, couleur gris-bleu très foncé
        Undo.RecordObject(shadowMaterial, "Preset pénombre");
        shadowMaterial.SetFloat("_Softness", 0.02f);
        shadowMaterial.SetFloat("_Opacity", 0.7f);
        shadowMaterial.SetFloat("_DepthGradient", 0.6f);
        shadowMaterial.SetColor("_ShadowColor", new Color(0.04f, 0.05f, 0.08f, 1f));
        EditorUtility.SetDirty(shadowMaterial);
    }

    void FitToSpace(DecalProjector projector)
    {
        // 4. On part du sol sous la zone
        Vector3 origin = projector.transform.position + Vector3.up * 0.5f;
        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit floor, 50f))
        {
            EditorUtility.DisplayDialog("Zone d'ombre", "Pas de sol trouvé sous la zone.", "OK");
            return;
        }
        Vector3 center = floor.point + Vector3.up * 0.5f;

        // 5. On cherche les murs à gauche/droite (X) et devant/derrière (Z)
        Vector3 size = projector.size;
        FitAxis(ref center, ref size.x, Vector3.right);
        FitAxis(ref center, ref size.y, Vector3.forward);

        // 6. On cherche le plafond pour la hauteur
        float height = Physics.Raycast(center, Vector3.up, out RaycastHit ceiling, 20f)
            ? ceiling.distance + 0.5f
            : size.z;
        size.z = height + 0.1f;

        // 7. La boîte va du sol jusqu'au plafond, projetée vers le bas
        Undo.RecordObject(projector.transform, "Ajuster zone d'ombre");
        Undo.RecordObject(projector, "Ajuster zone d'ombre");
        projector.transform.SetPositionAndRotation(
            new Vector3(center.x, floor.point.y + height / 2f, center.z),
            Quaternion.Euler(90f, 0f, 0f));
        projector.pivot = Vector3.zero;
        projector.size = size;
    }

    void FitAxis(ref Vector3 center, ref float length, Vector3 axis)
    {
        // Les deux murs trouvés : la zone va de l'un à l'autre. Un côté ouvert : on garde la longueur actuelle.
        bool hitA = Physics.Raycast(center, axis, out RaycastHit a, 20f);
        bool hitB = Physics.Raycast(center, -axis, out RaycastHit b, 20f);
        if (!hitA || !hitB) return;
        length = a.distance + b.distance;
        center += axis * (a.distance - b.distance) / 2f;
    }

    void Create()
    {
        if (shadowMaterial == null)
        {
            EditorUtility.DisplayDialog("Zone d'ombre", "Mets un Material dans 'Material'.", "OK");
            return;
        }

        // 3. On vise le centre de la vue Scene et on cherche la surface touchée
        SceneView view = SceneView.lastActiveSceneView;
        if (view == null)
        {
            EditorUtility.DisplayDialog("Zone d'ombre", "Ouvre la fenêtre Scene.", "OK");
            return;
        }

        Ray ray = view.camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 position = view.pivot;
        Vector3 normal = Vector3.up;
        if (Physics.Raycast(ray, out RaycastHit hit, 500f))
        {
            position = hit.point;
            normal = hit.normal;
        }

        // 4. Mode sol : on se décolle un peu de la surface visée, puis on descend tout droit jusqu'au sol
        Quaternion rotation = Quaternion.LookRotation(-normal);
        if (alwaysOnFloor)
        {
            Vector3 start = position + normal * 0.2f + Vector3.up * 0.5f;
            if (Physics.Raycast(start, Vector3.down, out RaycastHit floorHit, 50f))
                position = floorHit.point;
            rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        // 5. On crée le projecteur, tourné vers la surface
        GameObject zone = new GameObject("ShadowZone");
        Undo.RegisterCreatedObjectUndo(zone, "Créer zone d'ombre");
        zone.transform.SetPositionAndRotation(position, rotation);

        DecalProjector projector = zone.AddComponent<DecalProjector>();
        projector.material = shadowMaterial;
        projector.size = new Vector3(size.x, size.y, depth);
        projector.pivot = Vector3.zero;

        Selection.activeGameObject = zone;
    }

    void DrawSlider(string property, string label, float min, float max)
    {
        if (!shadowMaterial.HasProperty(property)) return;
        float value = EditorGUILayout.Slider(label, shadowMaterial.GetFloat(property), min, max);
        if (Mathf.Approximately(value, shadowMaterial.GetFloat(property))) return;
        Undo.RecordObject(shadowMaterial, "Régler ombre");
        shadowMaterial.SetFloat(property, value);
    }

    void DrawColor(string property, string label)
    {
        if (!shadowMaterial.HasProperty(property)) return;
        Color value = EditorGUILayout.ColorField(label, shadowMaterial.GetColor(property));
        if (value == shadowMaterial.GetColor(property)) return;
        Undo.RecordObject(shadowMaterial, "Régler ombre");
        shadowMaterial.SetColor(property, value);
    }
}
