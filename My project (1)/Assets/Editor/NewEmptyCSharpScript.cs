using UnityEngine;
using UnityEditor;

public class ShowroomNormalizer : EditorWindow
{
    private enum FitMode
    {
        LatoMaggiore, // Entra in un cubo di lato target (più sicuro per forme piatte o lunghe)
        AltezzaY      // Forza la stessa altezza verticale (asse Y)
    }

    private FitMode fitMode = FitMode.LatoMaggiore;
    private float targetSize = 2f;
    private bool snapToGround = true;
    private float groundY = 0f;
    private bool arrangeInGrid = false;
    private int columns = 6;
    private float spacing = 3f;

    [MenuItem("Tools/Showroom/Normalizza Dimensioni")]
    public static void OpenWindow()
    {
        GetWindow<ShowroomNormalizer>("Showroom Normalizer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Normalizzazione asset selezionati", EditorStyles.boldLabel);

        fitMode = (FitMode)EditorGUILayout.EnumPopup("Modalità", fitMode);
        targetSize = Mathf.Max(0.01f, EditorGUILayout.FloatField("Dimensione target (m)", targetSize));

        EditorGUILayout.Space();
        snapToGround = EditorGUILayout.Toggle("Appoggia base sul piano", snapToGround);
        if (snapToGround)
        {
            groundY = EditorGUILayout.FloatField("Quota piano (Y)", groundY);
        }

        EditorGUILayout.Space();
        arrangeInGrid = EditorGUILayout.Toggle("Disponi in griglia (alfabetico)", arrangeInGrid);
        if (arrangeInGrid)
        {
            columns = Mathf.Max(1, EditorGUILayout.IntField("Colonne per riga", columns));
            spacing = Mathf.Max(0.1f, EditorGUILayout.FloatField("Passo griglia (m)", spacing));
        }

        EditorGUILayout.Space();
        if (GUILayout.Button("Applica agli oggetti selezionati"))
        {
            NormalizeSelection();
        }
    }

    private void NormalizeSelection()
    {
        Transform[] selected = Selection.GetTransforms(SelectionMode.TopLevel | SelectionMode.Editable);
        if (selected.Length == 0)
        {
            Debug.LogWarning("Seleziona prima gli oggetti nella Hierarchy.");
            return;
        }

        System.Array.Sort(selected, (a, b) =>
            string.Compare(a.name, b.name, System.StringComparison.OrdinalIgnoreCase));

        Undo.SetCurrentGroupName("Normalizza dimensioni showroom");
        int undoGroup = Undo.GetCurrentGroup();

        int index = 0;
        int processed = 0;

        foreach (Transform t in selected)
        {
            if (!t.gameObject.scene.IsValid()) continue;
            if (!TryGetWorldBounds(t.gameObject, out Bounds bounds)) continue;

            float currentSize = fitMode == FitMode.LatoMaggiore
                ? Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z)
                : bounds.size.y;

            if (currentSize <= 0.0001f) continue;

            float factor = targetSize / currentSize;

            Undo.RecordObject(t, "Normalizza asset");

            // Calcolo analitico delle nuove coordinate per evitare cache stantie sugli SkinnedMeshRenderer
            Vector3 pivot = t.position;
            Vector3 newCenter = pivot + (bounds.center - pivot) * factor;
            float newMinY = pivot.y + (bounds.min.y - pivot.y) * factor;

            t.localScale *= factor;

            Vector3 delta = Vector3.zero;
            if (snapToGround)
            {
                delta.y = groundY - newMinY;
            }

            if (arrangeInGrid)
            {
                int col = index % columns;
                int row = index / columns;
                Vector3 targetCenterXZ = new Vector3(col * spacing, 0f, -row * spacing);
                delta.x = targetCenterXZ.x - newCenter.x;
                delta.z = targetCenterXZ.z - newCenter.z;
                index++;
            }

            t.position += delta;
            processed++;
        }

        Undo.CollapseUndoOperations(undoGroup);
        Debug.Log($"Normalizzati {processed} oggetti.");
    }

    private static bool TryGetWorldBounds(GameObject root, out Bounds bounds)
    {
        bounds = default;
        bool hasBounds = false;

        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(false))
        {
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer))
                continue;

            if (!hasBounds)
            {
                bounds = r.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(r.bounds);
            }
        }
        return hasBounds;
    }
}