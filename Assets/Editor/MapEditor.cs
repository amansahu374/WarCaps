using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;


#region Script Summary
//--------------------------------------
//this script is
//--------------------------------------
#endregion

[CustomEditor(typeof(MapGenerator))]
public class MapEditor : Editor
{
    public override void OnInspectorGUI()
    {
        MapGenerator map = target as MapGenerator;

        if (DrawDefaultInspector() || GUILayout.Button("Generate Map"))
        {
            map.GenerateMap();
        }
    }
}
