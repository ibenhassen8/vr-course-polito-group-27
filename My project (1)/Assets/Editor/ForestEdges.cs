using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ForestEdges : EditorWindow
{
    float wallHeight = 8f;
    float band = 8f;
    float spacing = 3.5f;
    bool makeWalls = true;
    bool makeTrees = true;
    bool innerWalls = true;

    [MenuItem("Tools/Ritual/Bordi del bosco (muri + alberi)")]
    static void Open() => GetWindow<ForestEdges>("Bordi del bosco");

    void OnGUI()
    {
        EditorGUILayout.HelpBox("Trova i bordi dove non c'e' terreno accanto (bordo esterno e buchi). Mette muri invisibili e una fascia di alberi solo li'.", MessageType.Info);
        makeWalls = EditorGUILayout.Toggle("Muri invisibili", makeWalls);
        wallHeight = EditorGUILayout.FloatField("Altezza muri (m)", wallHeight);
        innerWalls = EditorGUILayout.Toggle("Muro davanti agli alberi", innerWalls);
        makeTrees = EditorGUILayout.Toggle("Alberi lungo i bordi", makeTrees);
        band = EditorGUILayout.Slider("Larghezza fascia alberi (m)", band, 2f, 15f);
        spacing = EditorGUILayout.Slider("Distanza tra alberi (m)", spacing, 1.5f, 8f);
        if (GUILayout.Button("Crea")) Build();
        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("Se ci sono file di alberi DENTRO il bosco (sui confini tra un pezzo e l'altro), questo pulsante li toglie e cancella i vecchi muri.", MessageType.None);
        if (GUILayout.Button("Togli alberi e muri sbagliati (bordi interni)")) CleanInterior();
    }

    static Terrain[] All() => FindObjectsByType<Terrain>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

    static bool Covered(Terrain[] all, Vector3 p)
    {
        foreach (var t in all)
        {
            var o = t.transform.position; var s = t.terrainData.size;
            if (p.x >= o.x && p.x <= o.x + s.x && p.z >= o.z && p.z <= o.z + s.z) return true;
        }
        return false;
    }

    struct Side { public Vector3 a, outward; public Vector3 along; public float length; }

    static IEnumerable<Side> Sides(Terrain t)
    {
        var o = t.transform.position; var s = t.terrainData.size;
        yield return new Side { a = o, along = Vector3.forward, length = s.z, outward = Vector3.left };
        yield return new Side { a = o + new Vector3(s.x, 0, 0), along = Vector3.forward, length = s.z, outward = Vector3.right };
        yield return new Side { a = o, along = Vector3.right, length = s.x, outward = Vector3.back };
        yield return new Side { a = o + new Vector3(0, 0, s.z), along = Vector3.right, length = s.x, outward = Vector3.forward };
    }

    void Build()
    {
        var all = All();
        if (all.Length == 0) return;

        Transform walls = null;
        if (makeWalls)
        {
            var go = new GameObject("AutoBoundaries");
            Undo.RegisterCreatedObjectUndo(go, "Bordi del bosco");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, all[0].gameObject.scene);
            walls = go.transform;
        }

        int wallCount = 0, treeCount = 0;
        foreach (var t in all)
        {
            var data = t.terrainData; var size = data.size; var o = t.transform.position;
            var trees = new List<TreeInstance>(data.treeInstances);
            bool changed = false;

            foreach (var side in Sides(t))
            {
                float runStart = -1f;
                for (float d = 0f; d <= side.length + 0.01f; d += 1f)
                {
                    var edge = side.a + side.along * Mathf.Min(d, side.length);
                    bool open = d < side.length && !Covered(all, edge + side.outward * 0.5f + side.along * 0.5f);

                    if (open && runStart < 0) runStart = d;
                    if ((!open || d >= side.length) && runStart >= 0)
                    {
                        float runEnd = Mathf.Min(d, side.length);
                        if (makeWalls) { MakeWall(walls, t, side, runStart, runEnd, 0f); wallCount++; }
                        if (makeWalls && innerWalls) { MakeWall(walls, t, side, runStart - band, runEnd + band, band); wallCount++; }
                        if (makeTrees && data.treePrototypes.Length > 0)
                            treeCount += AddTrees(trees, t, side, runStart, runEnd);
                        changed |= makeTrees;
                        runStart = -1f;
                    }
                }
            }

            if (changed)
            {
                Undo.RegisterCompleteObjectUndo(data, "Bordi del bosco");
                data.SetTreeInstances(trees.ToArray(), true);
                t.Flush();
                EditorUtility.SetDirty(data);
            }
        }
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Bordi del bosco", "Creati " + wallCount + " muri e " + treeCount + " alberi.", "OK");
    }

    void MakeWall(Transform parent, Terrain t, Side side, float from, float to, float inset)
    {
        var mid = side.a + side.along * ((from + to) * 0.5f) - side.outward * inset;
        float y = t.SampleHeight(mid) + t.transform.position.y;
        var w = new GameObject(inset > 0 ? "Wall_Trees" : "Wall_Edge");
        w.transform.SetParent(parent, false);
        w.transform.position = new Vector3(mid.x, y + wallHeight * 0.5f, mid.z) + (inset > 0 ? Vector3.zero : side.outward * 0.5f);
        var box = w.AddComponent<BoxCollider>();
        float len = to - from;
        box.size = side.along == Vector3.forward ? new Vector3(1f, wallHeight, len) : new Vector3(len, wallHeight, 1f);
    }

    int AddTrees(List<TreeInstance> trees, Terrain t, Side side, float from, float to)
    {
        var data = t.terrainData; var size = data.size; var o = t.transform.position;
        int n = 0;
        for (float a = from + spacing * 0.5f; a < to; a += spacing)
        for (float depth = 1f; depth < band; depth += spacing)
        {
            var p = side.a + side.along * (a + Random.Range(-spacing * 0.4f, spacing * 0.4f))
                    - side.outward * (depth + Random.Range(0f, spacing * 0.5f));
            float nx = (p.x - o.x) / size.x, nz = (p.z - o.z) / size.z;
            if (nx <= 0 || nx >= 1 || nz <= 0 || nz >= 1) continue;
            float sc = Random.Range(0.6f, 0.9f);
            trees.Add(new TreeInstance
            {
                position = new Vector3(nx, 0f, nz),
                prototypeIndex = Random.Range(0, data.treePrototypes.Length),
                widthScale = sc, heightScale = sc,
                rotation = Random.Range(0f, Mathf.PI * 2f),
                color = Color.white, lightmapColor = Color.white
            });
            n++;
        }
        return n;
    }

    void CleanInterior()
    {
        var all = All();
        int removed = 0;
        foreach (var t in all)
        {
            var data = t.terrainData; var size = data.size; var o = t.transform.position;
            var keep = new List<TreeInstance>();
            foreach (var tree in data.treeInstances)
            {
                var p = o + Vector3.Scale(tree.position, size);
                bool bad = false;
                foreach (var side in Sides(t))
                {
                    var rel = p - side.a;
                    float along = Vector3.Dot(rel, side.along);
                    float inside = -Vector3.Dot(rel, side.outward);
                    if (along < 0 || along > side.length || inside > band + spacing) continue;
                    var outside = side.a + side.along * along + side.outward * 0.5f;
                    if (Covered(all, outside)) { bad = true; break; }
                }
                if (bad) removed++; else keep.Add(tree);
            }
            Undo.RegisterCompleteObjectUndo(data, "Pulisci bordi interni");
            data.SetTreeInstances(keep.ToArray(), true);
            t.Flush();
            EditorUtility.SetDirty(data);
        }
        foreach (var go in GameObject.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (go != null && go.name == "AutoBoundaries") Undo.DestroyObjectImmediate(go.gameObject);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Bordi del bosco", "Tolti " + removed + " alberi dai bordi interni e cancellati i vecchi muri. Ora premi Crea.", "OK");
    }
}
