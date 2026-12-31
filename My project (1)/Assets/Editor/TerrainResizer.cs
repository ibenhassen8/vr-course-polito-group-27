using UnityEditor;
using UnityEngine;

public class TerrainResizer : EditorWindow
{
    float factor = 0.5f;

    [MenuItem("Tools/Ritual/Ridimensiona tutti i terreni")]
    static void Open() => GetWindow<TerrainResizer>("Ridimensiona terreni");

    void OnGUI()
    {
        var terrains = FindObjectsByType<Terrain>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        EditorGUILayout.LabelField("Terreni trovati nelle scene aperte: " + terrains.Length);
        if (terrains.Length > 0)
        {
            var s = terrains[0].terrainData.size;
            EditorGUILayout.LabelField("Ogni pezzo ora: " + s.x + " x " + s.z + " m");
        }
        EditorGUILayout.Space();
        factor = EditorGUILayout.Slider("Fattore (0.5 = meta')", factor, 0.1f, 1f);
        EditorGUILayout.HelpBox("Rimpicciolisce larghezza e lunghezza di ogni pezzo e lo riavvicina al centro, cosi' la forma resta uguale. L'altezza delle colline non cambia. Gli alberi dipinti seguono il terreno.", MessageType.Info);

        if (GUILayout.Button("Ridimensiona"))
        {
            if (!EditorUtility.DisplayDialog("Ridimensiona terreni", "Ridimensionare " + terrains.Length + " terreni di " + factor + "?", "Si'", "Annulla")) return;
            foreach (var t in terrains)
            {
                var data = t.terrainData;
                Undo.RecordObject(data, "Ridimensiona terreni");
                Undo.RecordObject(t.transform, "Ridimensiona terreni");
                var size = data.size;
                data.size = new Vector3(size.x * factor, size.y, size.z * factor);
                var p = t.transform.position;
                t.transform.position = new Vector3(p.x * factor, p.y, p.z * factor);
                EditorUtility.SetDirty(data);
                EditorUtility.SetDirty(t);
            }
            AssetDatabase.SaveAssets();
        }
    }
}
