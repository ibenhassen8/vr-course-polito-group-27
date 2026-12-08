using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// INTERACTABLE 1 - Il Grimorio.
// 1a interazione: il libro chiuso si apre per magia (scintille + luce), poi compare il libro aperto.
// Interazioni successive: si apre / si chiude la pagina della ricetta a schermo, per leggerla da vicino.
// L'input arriva sempre dal sensore attraverso il contratto Interactable (nuovo Input System).
//
// Due modi per il libro chiuso:
//  A) "Closed Book" e "Open Book" assegnati: scambio tra due modelli.
//  B) Nessun libro chiuso: lo script crea una copertina che si ribalta.
public class GrimoireReveal : Interactable
{
    [Header("Modo A - scambio tra due modelli")]
    [Tooltip("Il modello del libro chiuso (figlio di questo oggetto).")]
    [SerializeField] GameObject closedBook;
    [Tooltip("Il modello del libro aperto (figlio di questo oggetto). NON questo oggetto stesso.")]
    [SerializeField] GameObject openBook;

    [Header("Modo B - copertina creata in automatico")]
    [SerializeField] Material coverMaterial;
    [SerializeField] bool flipUp;
    [SerializeField] bool flipSide;
    [SerializeField] float openAngle = 170f;
    [SerializeField] float openTime = 1.4f;

    [Header("Testi del prompt")]
    [SerializeField] string promptClosed = "Apri il Grimorio";
    [SerializeField] string promptRead = "Leggi la ricetta";
    [SerializeField] string promptCloseReading = "Chiudi la pagina";

    [Header("Pagina della ricetta (a schermo)")]
    [SerializeField] string recipeTitle = "Luce di Lucciole";
    [TextArea(8, 20)]
    [SerializeField] string recipeText =
        "Per risvegliare il bosco addormentato, raccogli:\n\n" +
        "  - una goccia di Rugiada di Luna, che brilla solo di notte\n" +
        "  - tre Bacche di Ginepro Argentato\n" +
        "  - una Piuma di Gufo Reale\n\n" +
        "Getta nel calderone, in quest'ordine:\n" +
        "  1. la Rugiada di Luna\n" +
        "  2. le Bacche di Ginepro\n" +
        "  3. la Piuma di Gufo\n\n" +
        "Il bosco ascolta. Procedi con cura.";
    [Tooltip("Se il giocatore si allontana oltre questa distanza (metri), la pagina si chiude da sola.")]
    [SerializeField] float closeReadingDistance = 4f;

    [Header("Magia")]
    [SerializeField] Color magicColor = new Color(0.55f, 0.85f, 1f);
    [SerializeField] float lightPeak = 1.5f;
    [SerializeField] float duration = 2.5f;

    ParticleSystem sparks;
    Light glow;
    Transform hinge;
    Vector3 hingeAxis;
    bool isOpen;
    bool playing;
    bool reading;
    int openedFrame = -1;
    GUIStyle titleStyle, textStyle, hintStyle;

    public override string Prompt => !isOpen ? promptClosed : reading ? promptCloseReading : promptRead;

    protected override void Awake()
    {
        base.Awake();

        Vector3 top = Vector3.up * 0.15f;
        var col = GetComponent<Collider>();
        if (col != null)
            top = transform.InverseTransformPoint(col.bounds.center + Vector3.up * col.bounds.extents.y);

        if (closedBook != null && openBook != null && openBook != gameObject)
        {
            closedBook.SetActive(true);
            openBook.SetActive(false);
        }
        else
        {
            if (openBook == gameObject)
                Debug.LogWarning("GrimoireReveal: 'Open Book' deve essere il modello del libro aperto, non l'oggetto Book.");
            var mf = GetComponentInChildren<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                BuildCover(mf, out Vector3 worldTop);
                top = transform.InverseTransformPoint(worldTop);
            }
            else isOpen = true;
        }

        sparks = MagicFX.CreateBurst(transform, top, magicColor, 80, 0.4f, 2f, 0.025f, -0.15f);
        var s = transform.lossyScale;
        sparks.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
        glow = MagicFX.CreatePointLight(transform, top, magicColor, 3f);
    }

    public override void Interact()
    {
        if (playing) return;

        if (!isOpen)
        {
            if (closedBook != null && openBook != null && openBook != gameObject) StartCoroutine(SwapThenReveal());
            else StartCoroutine(OpenThenReveal());
            return;
        }

        // Libro aperto: apre la pagina della ricetta. La chiusura e' gestita in Update,
        // cosi' funziona anche se nel frattempo il giocatore ha spostato lo sguardo.
        if (!reading)
        {
            reading = true;
            openedFrame = Time.frameCount;
        }
    }

    void Update()
    {
        if (!reading) return;

        var kb = Keyboard.current;
        bool pressed = InteractionSensor.PressedThisFrame || (kb != null && kb.escapeKey.wasPressedThisFrame);
        if (Time.frameCount != openedFrame && pressed)
        {
            reading = false;
            return;
        }

        var cam = Camera.main;
        if (cam == null || Vector3.Distance(cam.transform.position, transform.position) > closeReadingDistance)
            reading = false;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        reading = false;
    }

    IEnumerator SwapThenReveal()
    {
        playing = true;
        sparks.Play();
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            glow.intensity = lightPeak * Mathf.Sin(k * Mathf.PI);
            if (!isOpen && k >= 0.35f) // al culmine della magia il libro si apre
            {
                closedBook.SetActive(false);
                openBook.SetActive(true);
                isOpen = true;
                CompleteStep();
            }
            yield return null;
        }
        glow.intensity = 0f;
        playing = false;
    }

    IEnumerator OpenThenReveal()
    {
        playing = true;
        Quaternion closed = hinge.localRotation;
        Quaternion open = closed * Quaternion.AngleAxis(openAngle, hingeAxis);
        for (float t = 0; t < openTime; t += Time.deltaTime)
        {
            hinge.localRotation = Quaternion.Slerp(closed, open, Mathf.SmoothStep(0f, 1f, t / openTime));
            yield return null;
        }
        hinge.localRotation = open;
        isOpen = true;
        CompleteStep();

        sparks.Play();
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            glow.intensity = lightPeak * Mathf.Sin(t / duration * Mathf.PI);
            yield return null;
        }
        glow.intensity = 0f;
        playing = false;
    }

    void BuildCover(MeshFilter mf, out Vector3 worldTop)
    {
        Bounds b = mf.sharedMesh.bounds;
        Vector3 size = b.size;
        int up = 0;
        for (int i = 1; i < 3; i++) if (size[i] < size[up]) up = i;
        int w = (up + 1) % 3, s = (up + 2) % 3;
        if (size[s] > size[w]) { int t = w; w = s; s = t; }

        Vector3 upDir = Vector3.zero; upDir[up] = flipUp ? -1f : 1f;
        Vector3 wDir = Vector3.zero; wDir[w] = flipSide ? -1f : 1f;
        float thickness = Mathf.Max(size[up] * 0.15f, size[w] * 0.01f);
        float halfWidth = size[w] * 0.5f;

        hinge = new GameObject("CoverHinge").transform;
        hinge.SetParent(mf.transform, false);
        hinge.localPosition = b.center - wDir * halfWidth + upDir * (size[up] * 0.5f + thickness * 0.5f);
        hingeAxis = Vector3.Cross(wDir, upDir);

        var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cover.name = "Cover";
        Destroy(cover.GetComponent<Collider>());
        cover.transform.SetParent(hinge, false);
        cover.transform.localPosition = wDir * halfWidth;
        Vector3 cs = Vector3.zero;
        cs[up] = thickness; cs[w] = size[w] * 1.02f; cs[s] = size[s] * 1.04f;
        cover.transform.localScale = cs;
        if (coverMaterial != null) cover.GetComponent<Renderer>().sharedMaterial = coverMaterial;

        worldTop = mf.transform.TransformPoint(b.center + upDir * (size[up] * 0.5f + size[s] * 0.3f));
    }

    // La pagina della ricetta, color pergamena, al centro dello schermo.
    void OnGUI()
    {
        if (!reading) return;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.25f, 0.15f, 0.05f) }
            };
            textStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 19, wordWrap = true,
                normal = { textColor = new Color(0.2f, 0.12f, 0.05f) }
            };
            hintStyle = new GUIStyle(textStyle)
            {
                fontSize = 16, fontStyle = FontStyle.Italic, alignment = TextAnchor.LowerCenter
            };
        }

        float w = Mathf.Min(700, Screen.width * 0.8f);
        float h = Mathf.Min(640, Screen.height * 0.92f);
        var page = new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h);

        GUI.color = new Color(0.93f, 0.86f, 0.68f, 0.97f);
        GUI.DrawTexture(page, Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.Label(new Rect(page.x, page.y + 20, w, 50), recipeTitle, titleStyle);
        GUI.Label(new Rect(page.x + 40, page.y + 90, w - 80, h - 150), recipeText, textStyle);
        GUI.Label(new Rect(page.x, page.y, w, h - 15), "Premi " + InteractionSensor.KeyLabel + " per chiudere", hintStyle);
    }
}
