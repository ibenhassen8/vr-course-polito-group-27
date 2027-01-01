using UnityEditor;
using UnityEngine;

public static class FixLuciRadura
{
    [MenuItem("Tools/Ritual/Rimetti a posto le luci della radura")]
    static void Fix()
    {
        var group = GameObject.Find("Luce_Radura");
        if (group == null) group = GameObject.Find("Luci_Radura");
        if (group == null) { EditorUtility.DisplayDialog("Luci", "Non trovo Luce_Radura nella scena A2-Lighting.", "OK"); return; }

        var brew = Object.FindFirstObjectByType<CauldronBrew>();
        if (brew == null) { EditorUtility.DisplayDialog("Luci", "Non trovo il calderone.", "OK"); return; }

        Transform fire = null;
        foreach (var t in group.GetComponentsInChildren<Transform>(true))
            if (t.name == "CauldronFire") fire = t;
        if (fire == null) { EditorUtility.DisplayDialog("Luci", "Non trovo CauldronFire dentro Luce_Radura.", "OK"); return; }

        Vector3 c = brew.transform.position;
        Vector3 delta = new Vector3(c.x - fire.position.x, 0f, c.z - fire.position.z);

        Undo.RecordObject(group.transform, "Luci radura");
        group.transform.position += delta;

        int n = 0;
        foreach (var l in group.GetComponentsInChildren<Light>(true))
        {
            Undo.RecordObject(l, "Luci radura");
            l.lightmapBakeType = LightmapBakeType.Realtime;
            EditorUtility.SetDirty(l);
            n++;
        }

        EditorUtility.SetDirty(group);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(group.scene);
        EditorUtility.DisplayDialog("Luci", "Fatto: " + n + " luci spostate sul calderone e accese.", "OK");
    }
}
