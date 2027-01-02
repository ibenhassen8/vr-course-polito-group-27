using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ShowroomTableAligner : EditorWindow
{
    private enum RowAxis
    {
        Auto, // Sceglie da solo il lato più lungo del tavolo (X o Z)
        AsseX,
        AsseZ
    }

    private enum ScaleMode
    {
        MantieniAttuale,      // Non altera le proporzioni che hai già dato
        LatoMaggioreUniforme, // Tutti con lo stesso ingombro massimo
        AltezzaUniforme       // Tutti con la stessa altezza su Y
    }

    private enum SortOrder
    {
        PosizioneAttuale, // Mantiene l'ordine attuale lungo la fila
        Alfabetico,
        PiccoliAGrandi
    }

    private GameObject tableObject;
    private bool includeTableChildren = false;

    private RowAxis rowAxis = RowAxis.Auto;
    private SortOrder sortOrder = SortOrder.PiccoliAGrandi;

    private bool alignRotation = true;
    private bool resetXZRotation = false; // Lascia false per non ribaltare modelli esportati da Blender
    private float targetYaw = 0f;

    private ScaleMode scaleMode = ScaleMode.MantieniAttuale;
    private float targetSize = 0.5f;

    private float gapBetweenItems = 0.25f;
    private float edgeMargin = 0.2f;
    private float heightOffset = 0f;

    private bool wrapToMultipleRows = true;
    private float rowGap = 0.35f;
    private float depthOffset = 0f;

    private class ItemData
    {
        public Transform transform;
        public Bounds bounds;
        public float rowWidth;
        public float depth;
        public float maxSide;
    }

    [MenuItem("Tools/Showroom/Allinea in Fila sul Tavolo")]
    public static void OpenWindow()
    {
        GetWindow<ShowroomTableAligner>("Table Aligner");
    }

    private void OnGUI()
    {
        GUILayout.Label("Tavolo di riferimento", EditorStyles.boldLabel);
        tableObject = (GameObject)EditorGUILayout.ObjectField("Tavolo", tableObject, typeof(GameObject), true);
        includeTableChildren = EditorGUILayout.Toggle("Includi figli del tavolo", includeTableChildren);

        EditorGUILayout.Space();
        GUILayout.Label("Disposizione", EditorStyles.boldLabel);
        rowAxis = (RowAxis)EditorGUILayout.EnumPopup("Direzione fila", rowAxis);
        sortOrder = (SortOrder)EditorGUILayout.EnumPopup("Ordine oggetti", sortOrder);
        gapBetweenItems = Mathf.Max(0f, EditorGUILayout.FloatField("Spazio tra oggetti (m)", gapBetweenItems));
        edgeMargin = Mathf.Max(0f, EditorGUILayout.FloatField("Margine dai bordi (m)", edgeMargin));
        wrapToMultipleRows = EditorGUILayout.Toggle("Vai a capo su più file", wrapToMultipleRows);
        if (wrapToMultipleRows)
        {
            rowGap = Mathf.Max(0f, EditorGUILayout.FloatField("Spazio tra file (m)", rowGap));
        }
        depthOffset = EditorGUILayout.FloatField("Spostamento avanti/dietro (m)", depthOffset);
        heightOffset = EditorGUILayout.FloatField("Altezza extra sopra piano (m)", heightOffset);

        EditorGUILayout.Space();
        GUILayout.Label("Rotazione", EditorStyles.boldLabel);
        alignRotation = EditorGUILayout.Toggle("Uniforma rotazione", alignRotation);
        if (alignRotation)
        {
            targetYaw = EditorGUILayout.FloatField("Angolo Y (gradi)", targetYaw);
            resetXZRotation = EditorGUILayout.Toggle("Azzera anche X e Z", resetXZRotation);
        }

        EditorGUILayout.Space();
        GUILayout.Label("Scala", EditorStyles.boldLabel);
        scaleMode = (ScaleMode)EditorGUILayout.EnumPopup("Modalità scala", scaleMode);
        if (scaleMode != ScaleMode.MantieniAttuale)
        {
            targetSize = Mathf.Max(0.01f, EditorGUILayout.FloatField("Dimensione target (m)", targetSize));
        }

        EditorGUILayout.Space();
        if (GUILayout.Button("Allinea gli oggetti selezionati"))
        {
            AlignSelectionOnTable();
        }
    }

    private void AlignSelectionOnTable()
    {
        if (tableObject == null)
        {
            Debug.LogWarning("Trascina prima il tavolo di marmo nel campo 'Tavolo'.");
            return;
        }

        if (!TryGetTableBounds(tableObject, includeTableChildren, out Bounds tableBounds))
        {
            Debug.LogWarning("Il tavolo selezionato non ha un Renderer o un Collider leggibile.");
            return;
        }

        Transform[] selected = Selection.GetTransforms(SelectionMode.TopLevel | SelectionMode.Editable);
        if (selected.Length == 0)
        {
            Debug.LogWarning("Seleziona nella Hierarchy gli oggetti da mettere sul tavolo.");
            return;
        }

        bool axisIsX = rowAxis == RowAxis.AsseX ||
                       (rowAxis == RowAxis.Auto && tableBounds.size.x >= tableBounds.size.z);

        Undo.SetCurrentGroupName("Allinea oggetti in fila sul tavolo");
        int undoGroup = Undo.GetCurrentGroup();

        List<ItemData> items = new List<ItemData>();

        foreach (Transform t in selected)
        {
            if (!t.gameObject.scene.IsValid()) continue;
            if (t.gameObject == tableObject) continue;
            if (!TryGetWorldBounds(t.gameObject, out Bounds initialBounds)) continue;

            Undo.RecordObject(t, "Allinea oggetto sul tavolo");

            if (alignRotation)
            {
                if (resetXZRotation)
                {
                    t.rotation = Quaternion.Euler(0f, targetYaw, 0f);
                }
                else
                {
                    float deltaYaw = targetYaw - t.eulerAngles.y;
                    t.rotation = Quaternion.AngleAxis(deltaYaw, Vector3.up) * t.rotation;
                }
            }

            if (scaleMode != ScaleMode.MantieniAttuale && TryGetWorldBounds(t.gameObject, out Bounds preScaleBounds))
            {
                float currentSize = scaleMode == ScaleMode.LatoMaggioreUniforme
                    ? Mathf.Max(preScaleBounds.size.x, preScaleBounds.size.y, preScaleBounds.size.z)
                    : preScaleBounds.size.y;

                if (currentSize > 0.0001f)
                {
                    t.localScale *= (targetSize / currentSize);
                }
            }

            if (!TryGetWorldBounds(t.gameObject, out Bounds finalBounds)) continue;

            items.Add(new ItemData
            {
                transform = t,
                bounds = finalBounds,
                rowWidth = axisIsX ? finalBounds.size.x : finalBounds.size.z,
                depth = axisIsX ? finalBounds.size.z : finalBounds.size.x,
                maxSide = Mathf.Max(finalBounds.size.x, finalBounds.size.y, finalBounds.size.z)
            });
        }

        if (items.Count == 0)
        {
            Debug.LogWarning("Nessun oggetto valido con mesh trovato nella selezione.");
            return;
        }

        switch (sortOrder)
        {
            case SortOrder.Alfabetico:
                items.Sort((a, b) =>
                    string.Compare(a.transform.name, b.transform.name, System.StringComparison.OrdinalIgnoreCase));
                break;
            case SortOrder.PiccoliAGrandi:
                items.Sort((a, b) => a.maxSide.CompareTo(b.maxSide));
                break;
            case SortOrder.PosizioneAttuale:
                items.Sort((a, b) =>
                {
                    float pa = axisIsX ? a.bounds.center.x : a.bounds.center.z;
                    float pb = axisIsX ? b.bounds.center.x : b.bounds.center.z;
                    return pa.CompareTo(pb);
                });
                break;
        }

        float tableLength = axisIsX ? tableBounds.size.x : tableBounds.size.z;
        float maxRowLength = Mathf.Max(0.1f, tableLength - edgeMargin * 2f);

        List<List<ItemData>> rows = new List<List<ItemData>>();
        List<ItemData> currentRow = new List<ItemData>();
        float runningWidth = 0f;

        foreach (ItemData item in items)
        {
            float needed = currentRow.Count == 0 ? item.rowWidth : gapBetweenItems + item.rowWidth;
            if (wrapToMultipleRows && currentRow.Count > 0 && runningWidth + needed > maxRowLength)
            {
                rows.Add(currentRow);
                currentRow = new List<ItemData>();
                runningWidth = 0f;
                needed = item.rowWidth;
            }

            currentRow.Add(item);
            runningWidth += needed;
        }
        if (currentRow.Count > 0) rows.Add(currentRow);

        float[] rowWidths = new float[rows.Count];
        float[] rowDepths = new float[rows.Count];
        float totalDepth = 0f;

        for (int r = 0; r < rows.Count; r++)
        {
            float w = 0f;
            float d = 0f;
            for (int i = 0; i < rows[r].Count; i++)
            {
                w += rows[r][i].rowWidth;
                if (i > 0) w += gapBetweenItems;
                if (rows[r][i].depth > d) d = rows[r][i].depth;
            }
            rowWidths[r] = w;
            rowDepths[r] = d;
            totalDepth += d;
            if (r > 0) totalDepth += rowGap;
        }

        float topY = tableBounds.max.y + heightOffset;
        float tableCenterRow = axisIsX ? tableBounds.center.x : tableBounds.center.z;
        float tableCenterDepth = (axisIsX ? tableBounds.center.z : tableBounds.center.x) + depthOffset;
        float depthCursor = tableCenterDepth - totalDepth * 0.5f;

        for (int r = 0; r < rows.Count; r++)
        {
            float rowCenterDepth = depthCursor + rowDepths[r] * 0.5f;
            float rowCursor = tableCenterRow - rowWidths[r] * 0.5f;

            foreach (ItemData item in rows[r])
            {
                float targetCenterRow = rowCursor + item.rowWidth * 0.5f;
                float currentCenterRow = axisIsX ? item.bounds.center.x : item.bounds.center.z;
                float currentCenterDepth = axisIsX ? item.bounds.center.z : item.bounds.center.x;

                Vector3 delta = Vector3.zero;
                delta.y = topY - item.bounds.min.y;

                if (axisIsX)
                {
                    delta.x = targetCenterRow - currentCenterRow;
                    delta.z = rowCenterDepth - currentCenterDepth;
                }
                else
                {
                    delta.z = targetCenterRow - currentCenterRow;
                    delta.x = rowCenterDepth - currentCenterDepth;
                }

                item.transform.position += delta;
                rowCursor += item.rowWidth + gapBetweenItems;
            }

            depthCursor += rowDepths[r] + rowGap;
        }

        Undo.CollapseUndoOperations(undoGroup);
        SceneView.RepaintAll();
        Debug.Log($"Allineati {items.Count} oggetti su {rows.Count} file sul tavolo '{tableObject.name}'.");
    }

    private static bool TryGetTableBounds(GameObject table, bool includeChildren, out Bounds bounds)
    {
        if (includeChildren && TryGetWorldBounds(table, out bounds))
        {
            return true;
        }

        Renderer r = table.GetComponent<Renderer>();
        if (r != null)
        {
            bounds = r.bounds;
            return true;
        }

        Collider c = table.GetComponent<Collider>();
        if (c != null)
        {
            bounds = c.bounds;
            return true;
        }

        return TryGetWorldBounds(table, out bounds);
    }

    private static bool TryGetWorldBounds(GameObject root, out Bounds bounds)
    {
        bounds = default;
        bool hasBounds = false;

        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(false))
        {
            if (r is MeshRenderer)
            {
                MeshFilter mf = r.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    EncapsulateLocalBounds(ref bounds, ref hasBounds, mf.sharedMesh.bounds, mf.transform.localToWorldMatrix);
                    continue;
                }
                EncapsulateBounds(ref bounds, ref hasBounds, r.bounds);
            }
            else if (r is SkinnedMeshRenderer)
            {
                EncapsulateBounds(ref bounds, ref hasBounds, r.bounds);
            }
        }

        return hasBounds;
    }

    private static void EncapsulateLocalBounds(ref Bounds worldBounds, ref bool hasBounds, Bounds localBounds, Matrix4x4 matrix)
    {
        Vector3 c = localBounds.center;
        Vector3 e = localBounds.extents;

        for (int sx = -1; sx <= 1; sx += 2)
        {
            for (int sy = -1; sy <= 1; sy += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Vector3 worldPt = matrix.MultiplyPoint3x4(c + Vector3.Scale(e, new Vector3(sx, sy, sz)));
                    if (!hasBounds)
                    {
                        worldBounds = new Bounds(worldPt, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                    {
                        worldBounds.Encapsulate(worldPt);
                    }
                }
            }
        }
    }

    private static void EncapsulateBounds(ref Bounds target, ref bool hasBounds, Bounds toAdd)
    {
        if (!hasBounds)
        {
            target = toAdd;
            hasBounds = true;
        }
        else
        {
            target.Encapsulate(toAdd);
        }
    }
}