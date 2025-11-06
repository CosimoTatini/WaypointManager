using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using Unity.VisualScripting;

[CustomEditor(typeof(WayPointManager))]

public class WaypointManagerEditor : Editor
{
    private SerializedProperty waypointsProp;
    private float computedLenght = -1;

    private void OnEnable()
    {
        waypointsProp = serializedObject.FindProperty("waypoints");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        WayPointManager waypoint = (WayPointManager)target;

        EditorGUILayout.LabelField("Waypoints", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(waypointsProp, true);

        EditorGUILayout.Space(10);

        //Collect From Children Button : riempie la lista dei figli seguendo la hierarchy
        if (GUILayout.Button("Collect From Children"))
        {
            Undo.RecordObject(waypoint, "Collect From Children");

            waypoint.waypoints.Clear();

            foreach (Transform child in waypoint.transform)
            {
                waypoint.waypoints.Add(child);
            }

            EditorUtility.SetDirty(waypoint);

        }

        //Sort by X : ordina i riferimenti in ordine X crescente
        if (GUILayout.Button("Sort by X"))
        {
            Undo.RecordObject(waypoint, "Sort by X");
            waypoint.waypoints.Sort((a, b) => a.position.x.CompareTo(b.position.x));
            EditorUtility.SetDirty(waypoint);
        }

        //Compute Lenght: calcola la somma delle distanze tra punti
        if (GUILayout.Button("Compute Lenght"))
        {
            computedLenght = ComputedPathLenght(waypoint.waypoints);
        }

        if (computedLenght >= 0f)
        {
            EditorGUILayout.LabelField($"Lunghezza totale: {computedLenght:F2}");
        }

        // Bake LineRenderer : creazione di un LineRenderer
        if(GUILayout.Button("Bake Linerenderer"))
        {
            BakeLineRenderer(waypoint);
        }

        serializedObject.ApplyModifiedProperties();
    }

    private float ComputedPathLenght(List<Transform> waypoints)
    {
        if (waypoints == null || waypoints.Count < 2)
            return 0f;

        
        List<Transform> safe = new List<Transform>();
        foreach (var w in waypoints)
            safe.Add(w); 

        float total = 0f;

        for (int i = 0; i < safe.Count - 1; i++)
        {
            if (safe[i] == null || safe[i + 1] == null)
                continue; 

            total += Vector3.Distance(safe[i].position, safe[i + 1].position);
        }

        return total;
        
    }

    private void BakeLineRenderer(WayPointManager waypoint)
    {
        Undo.RecordObject(waypoint.gameObject, "Bake Linerenderer");

        LineRenderer line= waypoint.GetComponent<LineRenderer>();

        if(!line)
        {
            line= waypoint.AddComponent<LineRenderer>();
        }
        line.positionCount= waypoint.waypoints.Count;

        for(int i = 0;i < waypoint.waypoints.Count;i++)
        {
            line.SetPosition(i, waypoint.waypoints[i].position);
        }
    }

    
}
