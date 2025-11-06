using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BatchWaypointManager
{
    [MenuItem("Tools/Paths/Batch Collect From Children")]
    private static void BatchCollect()
    {
        foreach (var obj in Selection.gameObjects)
        {
            WayPointManager waypoint= obj.GetComponent <WayPointManager>();
            
            if (!waypoint) continue;

            Undo.RecordObject(waypoint, "Batch Collect from Children");
            waypoint.waypoints.Clear();

            foreach(Transform child in waypoint.transform)
            {
                waypoint.waypoints.Add(child);
            }
            EditorUtility.SetDirty(waypoint);

        }
        Debug.Log("Batch collect completato!");
    }
}
