using UnityEditor;
using UnityEngine;

public class TerrainDepth : EditorWindow
{
    float depth = 2f;

    [MenuItem("Tools/Ritual/Spazio per scavare (abbassa il fondo)")]
    static void Open() => GetWindow<TerrainDepth>("Spazio per scavare");

    void OnGUI()
    {
        EditorGUILayout.HelpBox("Alza tutto il terreno di 'Profondita'' e lo sposta giu' della stessa quantita'. Il terreno resta dove lo vedi, ma ora puoi scavare con Shift.", MessageType.Info);
        depth = EditorGUILayout.FloatField("Profondita' (m)", depth);
        if (GUILayout.Button("Applica a tutti i terreni")) Apply();
    }

    void Apply()
    {
        var all = Object.FindObjectsByType<Terrain>(FindObjectsSortMode.None);
        int n = 0;
        foreach (var t in all)
        {
            var d = t.terrainData;
            Undo.RegisterCompleteObjectUndo(d, "Spazio per scavare");
            Undo.RecordObject(t.transform, "Spazio per scavare");
            int r = d.heightmapResolution;
            float[,] h = d.GetHeights(0, 0, r, r);
            float add = depth / d.size.y;
            for (int y = 0; y < r; y++)
                for (int x = 0; x < r; x++)
                    h[y, x] = Mathf.Clamp01(h[y, x] + add);
            d.SetHeights(0, 0, h);
            var p = t.transform.position;
            p.y -= depth;
            t.transform.position = p;
            d.SetTreeInstances(d.treeInstances, true);
            EditorUtility.SetDirty(d);
            n++;
        }
        Debug.Log("Fatto su " + n + " terreni: ora puoi scavare fino a " + depth + " m.");
    }
}
