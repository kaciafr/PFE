using System;
using System.Collections.Generic;
using System.Linq;
using Goblfin;
using Runtime.Project.Scripts.Core;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Editor
{
	// À placer dans un dossier "Editor".
	public class ElementSimulationSetupWindow : EditorWindow
	{
		private const string TriggerName = "ElementTrigger";

		private ObjectField prefabField, dataField, hotField, burnField;
		private RadioButtonGroup dataMode;
		private VisualElement existingPanel, newPanel;
		private TextField dataName, dataFolder;
		private FloatField padding;
		private HelpBox message;

		private ElementData newData;
		private readonly Dictionary<Type, Toggle> infoToggles = new Dictionary<Type, Toggle>();

		[MenuItem("Tools/Element Simulation/Ajouter à un prefab")]
		private static void Open()
		{
			var window = GetWindow<ElementSimulationSetupWindow>("Element Simulation");
			window.minSize = new Vector2(380, 450);
		}

		private void CreateGUI()
		{
			var scroll = new ScrollView();
			scroll.style.paddingLeft = scroll.style.paddingRight = 8;
			scroll.style.paddingTop = 8;
			rootVisualElement.Add(scroll);

			prefabField = CreateObjectField("Prefab", typeof(GameObject));
			if (Selection.activeObject is GameObject selected && EditorUtility.IsPersistent(selected))
				prefabField.value = selected;
			scroll.Add(prefabField);

			padding = new FloatField("Marge du trigger") { value = 0.1f };
			scroll.Add(padding);

			// ---------- Element Data ----------
			scroll.Add(CreateTitle("Element Data"));
			dataMode = new RadioButtonGroup("Source", new List<string> { "Existant", "Nouveau" }) { value = 0 };
			dataMode.RegisterValueChangedCallback(_ => RefreshDataMode());
			scroll.Add(dataMode);

			existingPanel = new VisualElement();
			dataField = CreateObjectField("Data", typeof(ElementData));
			existingPanel.Add(dataField);
			scroll.Add(existingPanel);

			newPanel = new VisualElement();
			dataName = new TextField("Nom") { value = "ED_Nouveau" };
			dataFolder = new TextField("Dossier") { value = "Assets" };
			newPanel.Add(dataName);
			newPanel.Add(dataFolder);
			newPanel.Add(new Button(PickFolder) { text = "Choisir le dossier..." });
			scroll.Add(newPanel);
			CreateNewDataDraft();

			// ---------- ElementInfo ----------
			scroll.Add(CreateTitle("Comportements (ElementInfo)"));
			infoToggles.Clear();
			foreach (var type in TypeCache.GetTypesDerivedFrom<ElementInfo>().Where(t => !t.IsAbstract).OrderBy(t => t.Name))
			{
				var toggle = new Toggle(type.Name);
				infoToggles.Add(type, toggle);
				scroll.Add(toggle);
			}

			// ---------- VFX ----------
			scroll.Add(CreateTitle("VFX (instanciés en enfants)"));
			hotField = CreateObjectField("Hot", typeof(ParticleSystem));
			burnField = CreateObjectField("Burn", typeof(ParticleSystem));
			scroll.Add(hotField);
			scroll.Add(burnField);

			var apply = new Button(Apply) { text = "Configurer le prefab" };
			apply.style.height = 30;
			apply.style.marginTop = 12;
			scroll.Add(apply);

			message = new HelpBox("", HelpBoxMessageType.None);
			message.style.display = DisplayStyle.None;
			scroll.Add(message);

			RefreshDataMode();
		}

		private void OnDisable()
		{
			if (newData != null && !EditorUtility.IsPersistent(newData))
				DestroyImmediate(newData);
		}

		private static ObjectField CreateObjectField(string label, Type type) =>
			new ObjectField(label) { objectType = type, allowSceneObjects = false };

		private static Label CreateTitle(string text)
		{
			var label = new Label(text);
			label.style.unityFontStyleAndWeight = FontStyle.Bold;
			label.style.marginTop = 10;
			return label;
		}

		private void RefreshDataMode()
		{
			bool isNew = dataMode.value == 1;
			existingPanel.style.display = isNew ? DisplayStyle.None : DisplayStyle.Flex;
			newPanel.style.display = isNew ? DisplayStyle.Flex : DisplayStyle.None;
		}

		// Data temporaire en mémoire : tous ses champs sont éditables avant d'être sauvegardés.
		private void CreateNewDataDraft()
		{
			newPanel.Q<InspectorElement>()?.RemoveFromHierarchy();
			if (newData == null || EditorUtility.IsPersistent(newData))
				newData = CreateInstance<ElementData>();
			newPanel.Add(new InspectorElement(newData));
		}

		private void PickFolder()
		{
			string path = EditorUtility.OpenFolderPanel("Dossier du Element Data", "Assets", "");
			if (string.IsNullOrEmpty(path)) return;

			if (path == Application.dataPath || path.StartsWith(Application.dataPath + "/"))
				dataFolder.value = "Assets" + path.Substring(Application.dataPath.Length);
			else
				Show("Choisis un dossier à l'intérieur de Assets.", HelpBoxMessageType.Error);
		}

		private void Apply()
		{
			var prefab = prefabField.value as GameObject;
			bool isNew = dataMode.value == 1;

			if (prefab == null || !EditorUtility.IsPersistent(prefab))
			{
				Show("Choisis un prefab du projet.", HelpBoxMessageType.Error);
				return;
			}
			var assetType = PrefabUtility.GetPrefabAssetType(prefab);
			if (assetType != PrefabAssetType.Regular && assetType != PrefabAssetType.Variant)
			{
				Show("Ce n'est pas un prefab modifiable (FBX ?). Crée d'abord un prefab.", HelpBoxMessageType.Error);
				return;
			}
			if (!isNew && dataField.value == null)
			{
				Show("Choisis un Element Data.", HelpBoxMessageType.Error);
				return;
			}
			if (isNew && (string.IsNullOrWhiteSpace(dataName.value) || !AssetDatabase.IsValidFolder(dataFolder.value)))
			{
				Show("Nom ou dossier du nouveau Data invalide.", HelpBoxMessageType.Error);
				return;
			}

			ElementData data = isNew ? SaveNewData() : (ElementData)dataField.value;
			if (data == null) return;

			string prefabPath = AssetDatabase.GetAssetPath(prefab);
			GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
			try
			{
				if (!root.TryGetComponent(out ElementSimulation simulation))
					simulation = root.AddComponent<ElementSimulation>();

				foreach (var pair in infoToggles)
					if (pair.Value.value && root.GetComponent(pair.Key) == null)
						root.AddComponent(pair.Key);

				BoxCollider box = SetupTrigger(root);

				var so = new SerializedObject(simulation);
				so.FindProperty("<ElementData>k__BackingField").objectReferenceValue = data;
				so.FindProperty("<Collider>k__BackingField").objectReferenceValue = box;
				so.FindProperty("root").objectReferenceValue = root;
				SetupVfx(so.FindProperty("hot"), hotField.value as ParticleSystem, root, "VFX_Hot");
				SetupVfx(so.FindProperty("burn"), burnField.value as ParticleSystem, root, "VFX_Burn");

				var vfx = so.FindProperty("vfxManager");
				if (vfx.objectReferenceValue == null)
					vfx.objectReferenceValue = root.GetComponentInChildren<VFXManager>(true);

				so.ApplyModifiedPropertiesWithoutUndo();

				var missing = new[] { "hot", "burn", "vfxManager" }
					.Where(n => so.FindProperty(n).objectReferenceValue == null)
					.ToList();

				PrefabUtility.SaveAsPrefabAsset(root, prefabPath, out bool success);

				if (!success)
					Show("La sauvegarde du prefab a échoué (voir la Console).", HelpBoxMessageType.Error);
				else if (missing.Count > 0)
					Show($"{prefab.name} configuré, mais à assigner : {string.Join(", ", missing)}.", HelpBoxMessageType.Warning);
				else
					Show($"{prefab.name} est prêt.", HelpBoxMessageType.Info);
			}
			finally
			{
				PrefabUtility.UnloadPrefabContents(root);
			}
		}

		private ElementData SaveNewData()
		{
			string path = AssetDatabase.GenerateUniqueAssetPath($"{dataFolder.value}/{dataName.value.Trim()}.asset");
			AssetDatabase.CreateAsset(newData, path);
			AssetDatabase.SaveAssets();

			ElementData saved = newData;

			// Repasse sur "Existant" pour ne pas recréer un doublon au clic suivant.
			dataField.value = saved;
			dataMode.value = 0;
			RefreshDataMode();
			CreateNewDataDraft();
			return saved;
		}

		private BoxCollider SetupTrigger(GameObject root)
		{
			// Calcul avant l'ajout des VFX : seuls les meshes comptent.
			Bounds bounds = default;
			bool hasBounds = false;

			foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
			{
				if (!(renderer is MeshRenderer || renderer is SkinnedMeshRenderer)) continue;

				Matrix4x4 toRoot = root.transform.worldToLocalMatrix * renderer.transform.localToWorldMatrix;
				Bounds local = renderer.localBounds;

				for (int i = 0; i < 8; i++)
				{
					var sign = new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
					Vector3 corner = toRoot.MultiplyPoint3x4(local.center + Vector3.Scale(local.extents, sign));

					if (!hasBounds)
					{
						bounds = new Bounds(corner, Vector3.zero);
						hasBounds = true;
					}
					else bounds.Encapsulate(corner);
				}
			}

			if (!hasBounds) bounds = new Bounds(Vector3.zero, Vector3.one);

			Transform child = root.transform.Find(TriggerName);
			if (child == null)
			{
				child = new GameObject(TriggerName).transform;
				child.SetParent(root.transform, false);
			}
			child.gameObject.layer = root.layer;

			if (!child.TryGetComponent(out BoxCollider box))
				box = child.gameObject.AddComponent<BoxCollider>();

			box.isTrigger = true;
			box.center = bounds.center;
			box.size = bounds.size + Vector3.one * (padding.value * 2f);
			return box;
		}

		private static void SetupVfx(SerializedProperty property, ParticleSystem source, GameObject root, string childName)
		{
			if (source == null) return;

			// Relancer l'outil remplace l'ancien VFX au lieu de l'empiler.
			Transform old = root.transform.Find(childName);
			if (old != null) DestroyImmediate(old.gameObject);

			var instance = (GameObject)PrefabUtility.InstantiatePrefab(source.gameObject, root.transform);
			instance.name = childName;
			property.objectReferenceValue = instance.GetComponent<ParticleSystem>();
		}

		private void Show(string text, HelpBoxMessageType type)
		{
			message.text = text;
			message.messageType = type;
			message.style.display = DisplayStyle.Flex;
		}
	}
}