using UnityEditor;
using UnityEngine;

public static class TerrainCopySettings
{
    [MenuItem("Tools/Ritual/Copia texture e alberi del terreno selezionato su tutti")]
    static void Copy()
    {
        var source = Selection.activeGameObject != null ? Selection.activeGameObject.GetComponent<Terrain>() : null;
        if (source == null)
        {
            EditorUtility.DisplayDialog("Copia terreno", "Seleziona prima il terreno 'modello' (quello con le texture e gli alberi giusti).", "OK");
            return;
        }

        var layers = source.terrainData.terrainLayers;
        var trees = source.terrainData.treePrototypes;
        var material = source.materialTemplate;
        int count = 0;

        foreach (var t in Object.FindObjectsByType<Terrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (t == source) continue;
            var data = t.terrainData;
            Undo.RecordObject(data, "Copia terreno");
            Undo.RecordObject(t, "Copia terreno");
            data.terrainLayers = layers;
            data.treePrototypes = trees;
            data.RefreshPrototypes();
            if (material != null) t.materialTemplate = material;
            EditorUtility.SetDirty(data);
            EditorUtility.SetDirty(t);
            count++;
        }
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Copia terreno", "Copiati texture e alberi su " + count + " terreni.", "OK");
    }
}
