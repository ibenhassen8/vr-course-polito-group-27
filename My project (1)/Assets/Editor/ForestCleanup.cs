using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ForestCleanup : EditorWindow
{
    bool clearPaths = true;
    float pathMargin = 3f;
    bool clearZones = true;
    float zoneMargin = 4f;
    float keepPercent = 60f;
    float sizeFactor = 0.7f;

    [MenuItem("Tools/Ritual/Pulisci alberi (sentieri e zone)")]
    static void Open() => GetWindow<ForestCleanup>("Pulisci alberi");

    void OnGUI()
    {
        EditorGUILayout.HelpBox("Toglie gli alberi dai sentieri dipinti (layer 'Sentiero') e dai dischi delle zone (figli di 'Layout'). Puo' anche diradare e rimpicciolire gli altri alberi.", MessageType.Info);
        clearPaths = EditorGUILayout.Toggle("Libera i sentieri", clearPaths);
        pathMargin = EditorGUILayout.Slider("Spazio extra ai lati (m)", pathMargin, 0f, 10f);
        clearZones = EditorGUILayout.Toggle("Libera le zone (Layout)", clearZones);
        zoneMargin = EditorGUILayout.Slider("Spazio extra intorno (m)", zoneMargin, 0f, 15f);
        keepPercent = EditorGUILayout.Slider("Alberi da tenere (%)", keepPercent, 10f, 100f);
        sizeFactor = EditorGUILayout.Slider("Grandezza alberi (x)", sizeFactor, 0.3f, 1.5f);
        if (GUILayout.Button("Pulisci")) Run();
    }

    void Run()
    {
        var zones = new List<(Vector3 c, float r)>();
        var layout = GameObject.Find("Layout");
        if (clearZones && layout != null)
            foreach (Transform z in layout.transform)
                zones.Add((z.position, z.lossyScale.x * 0.5f + zoneMargin));

        int before = 0, after = 0;
        foreach (var t in FindObjectsByType<Terrain>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            var data = t.terrainData;
            var trees = data.treeInstances;
            if (trees.Length == 0) continue;
            before += trees.Length;

            int pathLayer = -1;
            var layers = data.terrainLayers;
            for (int i = 0; i < layers.Length; i++)
                if (layers[i] != null && layers[i].name.ToLower().Contains("sentiero")) pathLayer = i;

            float[,,] alpha = pathLayer >= 0 && clearPaths ? data.GetAlphamaps(0, 0, data.alphamapWidth, data.alphamapHeight) : null;
            var size = data.size;
            var origin = t.transform.position;
            var keep = new List<TreeInstance>();

            foreach (var tree in trees)
            {
                Vector3 world = origin + Vector3.Scale(tree.position, size);
                bool remove = false;

                foreach (var z in zones)
                {
                    var d = world - z.c; d.y = 0;
                    if (d.magnitude < z.r) { remove = true; break; }
                }

                if (!remove && alpha != null && OnPath(alpha, pathLayer, tree.position, size, data.alphamapWidth, data.alphamapHeight))
                    remove = true;

                if (!remove && Random.value * 100f > keepPercent) remove = true;

                if (!remove)
                {
                    var n = tree;
                    n.widthScale *= sizeFactor;
                    n.heightScale *= sizeFactor;
                    keep.Add(n);
                }
            }

            Undo.RegisterCompleteObjectUndo(data, "Pulisci alberi");
            data.SetTreeInstances(keep.ToArray(), true);
            t.Flush();
            EditorUtility.SetDirty(data);
            after += keep.Count;
        }
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Pulisci alberi", "Alberi prima: " + before + "\nAlberi dopo: " + after, "OK");
    }

    bool OnPath(float[,,] alpha, int layer, Vector3 n, Vector3 size, int w, int h)
    {
        int cx = Mathf.Clamp(Mathf.RoundToInt(n.x * (w - 1)), 0, w - 1);
        int cy = Mathf.Clamp(Mathf.RoundToInt(n.z * (h - 1)), 0, h - 1);
        int r = Mathf.CeilToInt(pathMargin / size.x * (w - 1)) + 1;
        for (int y = Mathf.Max(0, cy - r); y <= Mathf.Min(h - 1, cy + r); y += Mathf.Max(1, r / 3))
        for (int x = Mathf.Max(0, cx - r); x <= Mathf.Min(w - 1, cx + r); x += Mathf.Max(1, r / 3))
            if (alpha[y, x, layer] > 0.25f) return true;
        return false;
    }
}
