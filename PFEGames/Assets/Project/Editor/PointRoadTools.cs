using Goblfin.PnjSystem;
using Goblfin.PnjSystem.Routine;
using UnityEditor;
using UnityEngine;

namespace Projet.Tools
{
    [CustomEditor(typeof(HumainBrain))]
    public class PointRoadTools : UnityEditor.Editor
    {
       private bool placingPoints = false;
       private Transform routeParent;

       public override void OnInspectorGUI()
       {
          DrawDefaultInspector();

          HumainBrain humainBrain = (HumainBrain)target;

          EditorGUILayout.Space();

          if (!placingPoints)
          {
             if (GUILayout.Button("Activer placement de points (clic dans la Scene)"))
             {
                placingPoints = true;
                EnsureRouteParent(humainBrain);
             }
          }
          else
          {
             EditorGUILayout.HelpBox("Clique dans la Scene View pour ajouter un point. Appuie sur Echap pour arrêter.", MessageType.Info);
             if (GUILayout.Button("Arrêter le placement"))
                placingPoints = false;
          }

          if (GUILayout.Button("Vider la routine"))
          {
             // détruit aussi les GameObjects, pas juste la liste
             foreach (PointTime pt in humainBrain.RoutinePattern)
             {
                if (pt != null)
                   Undo.DestroyObjectImmediate(pt.gameObject);
             }

             humainBrain.RoutinePattern.Clear();
             EditorUtility.SetDirty(humainBrain);
          }
       }

       private void EnsureRouteParent(HumainBrain humainBrain)
       {
          // si un parent existe déjà (nommé d'après le garde), on le réutilise
          string parentName = $"{humainBrain.gameObject.name}_PatrolRoute";
          GameObject existing = GameObject.Find(parentName);

          if (existing != null)
          {
             routeParent = existing.transform;
          }
          else
          {
             GameObject parentObj = new GameObject(parentName);
             Undo.RegisterCreatedObjectUndo(parentObj, "Créer parent de route");
             routeParent = parentObj.transform;
          }
       }

       private void OnSceneGUI()
       {
          if (!placingPoints) return;

          HumainBrain humainBrain = (HumainBrain)target;
          Event e = Event.current;

          if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
          {
             placingPoints = false;
             e.Use();
          }

          if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
          {
             Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

             if (Physics.Raycast(ray, out RaycastHit hit))
             {
                GameObject point = new GameObject($"PatrolPoint_{humainBrain.RoutinePattern.Count}");
                point.transform.position = hit.point;
                point.transform.SetParent(routeParent); // <- rangé dans le parent

                PointTime pt = point.AddComponent<PointTime>();
                humainBrain.RoutinePattern.Add(pt);

                Undo.RegisterCreatedObjectUndo(point, "Créer point de patrouille");
                EditorUtility.SetDirty(humainBrain);
             }

             e.Use();
          }
       }
    }
}