using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class HandPrintDecalWindow : EditorWindow
{
    public Material decalMaterial;
    public int count = 2;
    public Vector2 sizeRange = new Vector2(0.3f, 0.4f);
    public float depth = 0.2f;
    public float heightAboveSurface = 0.05f;
    public float minSpacing = 0.4f;
    public float edgeMargin = 0.15f;
    public bool randomRotation = true;
    public int seed = 1;

    const string ContainerName = "HandDecals";

    [MenuItem("Tools/Hand Prints/Placer des empreintes")]
    static void Open()
    {
        HandPrintDecalWindow w = GetWindow<HandPrintDecalWindow>("Hand Prints");
        w.minSize = new Vector2(320f, 380f);
        w.Show();
    }

    void OnGUI()
    {
        GameObject target = Selection.activeGameObject;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Objet sélectionné", EditorStyles.boldLabel);
        EditorGUILayout.LabelField(target != null ? target.name : "Aucun (clique sur ton coffre dans la Hierarchy)");

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Empreinte", EditorStyles.boldLabel);
        decalMaterial = (Material)EditorGUILayout.ObjectField("Decal Material", decalMaterial, typeof(Material), false);
        count = Mathf.Max(1, EditorGUILayout.IntField("Nombre", count));
        sizeRange = EditorGUILayout.Vector2Field("Taille (mini / maxi)", sizeRange);
        depth = EditorGUILayout.Slider("Profondeur", depth, 0.05f, 1f);
        heightAboveSurface = EditorGUILayout.FloatField("Hauteur au-dessus", heightAboveSurface);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Placement", EditorStyles.boldLabel);
        minSpacing = EditorGUILayout.FloatField("Distance mini entre mains", minSpacing);
        edgeMargin = EditorGUILayout.Slider("Marge des bords", edgeMargin, 0f, 0.4f);
        randomRotation = EditorGUILayout.Toggle("Rotation au hasard", randomRotation);

        EditorGUILayout.BeginHorizontal();
        seed = EditorGUILayout.IntField("Seed", seed);
        if (GUILayout.Button("Au hasard", GUILayout.Width(80f)))
            seed = Random.Range(0, 10000);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(target == null))
        {
            if (GUILayout.Button("Placer sur la sélection", GUILayout.Height(30f)))
                Place(target);
            if (GUILayout.Button("Supprimer les empreintes de la sélection"))
                Clear(target);
        }
    }

    void Place(GameObject root)
    {
        if (decalMaterial == null)
        {
            EditorUtility.DisplayDialog("Hand Prints", "Mets un Material dans 'Decal Material'.", "OK");
            return;
        }

        Clear(root);

        Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            EditorUtility.DisplayDialog("Hand Prints", "Cet objet n'a pas de Renderer.", "OK");
            return;
        }

        Bounds b = renderers[0].bounds;
        foreach (Renderer r in renderers) b.Encapsulate(r.bounds);

        // Colliders temporaires pour pouvoir lancer des rayons sur le modèle.
        List<Collider> temp = new List<Collider>();
        foreach (MeshFilter mf in root.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null || mf.GetComponent<Collider>() != null) continue;
            MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            temp.Add(mc);
        }
        Physics.SyncTransforms();

        GameObject containerGo = new GameObject(ContainerName);
        containerGo.transform.SetParent(root.transform, false);
        Undo.RegisterCreatedObjectUndo(containerGo, "Placer les empreintes");

        System.Random rng = new System.Random(seed);
        List<Vector3> points = new List<Vector3>();
        float marginX = b.size.x * edgeMargin;
        float marginZ = b.size.z * edgeMargin;
        int placed = 0;
        int attempts = 0;

        while (placed < count && attempts < 400)
        {
            attempts++;
            float x = Mathf.Lerp(b.min.x + marginX, b.max.x - marginX, (float)rng.NextDouble());
            float z = Mathf.Lerp(b.min.z + marginZ, b.max.z - marginZ, (float)rng.NextDouble());
            Vector3 origin = new Vector3(x, b.max.y + 1f, z);

            if (!TryHit(root.transform, origin, b.size.y + 2f, out RaycastHit hit)) continue;

            bool tooClose = false;
            foreach (Vector3 p in points)
            {
                if (Vector3.Distance(p, hit.point) < minSpacing) { tooClose = true; break; }
            }
            if (tooClose) continue;

            CreateDecal(containerGo.transform, hit, placed, rng);
            points.Add(hit.point);
            placed++;
        }

        foreach (Collider c in temp) DestroyImmediate(c);

        if (placed < count)
            Debug.LogWarning("Hand Prints : seulement " + placed + " empreinte(s) posée(s). Baisse la distance mini ou la marge des bords.");
    }

    void Clear(GameObject root)
    {
        Transform c = root.transform.Find(ContainerName);
        if (c != null) Undo.DestroyObjectImmediate(c.gameObject);
    }

    static bool TryHit(Transform root, Vector3 origin, float distance, out RaycastHit best)
    {
        best = default;
        float bestDist = float.MaxValue;
        bool found = false;
        foreach (RaycastHit h in Physics.RaycastAll(origin, Vector3.down, distance))
        {
            if (!h.collider.transform.IsChildOf(root)) continue;
            if (h.distance < bestDist) { bestDist = h.distance; best = h; found = true; }
        }
        return found;
    }

    void CreateDecal(Transform container, RaycastHit hit, int index, System.Random rng)
    {
        GameObject go = new GameObject("HandDecal_" + index);
        go.transform.SetParent(container, false);

        Vector3 n = hit.normal;
        Vector3 up = Mathf.Abs(Vector3.Dot(n, Vector3.forward)) > 0.9f ? Vector3.up : Vector3.forward;
        Quaternion rot = Quaternion.LookRotation(-n, up);
        if (randomRotation)
            rot *= Quaternion.AngleAxis((float)rng.NextDouble() * 360f, Vector3.forward);

        go.transform.SetPositionAndRotation(hit.point + n * heightAboveSurface, rot);

        DecalProjector d = go.AddComponent<DecalProjector>();
        d.material = decalMaterial;
        float s = Mathf.Lerp(sizeRange.x, sizeRange.y, (float)rng.NextDouble());
        d.size = new Vector3(s, s, depth);
        d.pivot = new Vector3(0f, 0f, depth * 0.5f);
    }
}