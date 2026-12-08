using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// INTERACTABLE - Il Corvo, spirito guida.
// All'inizio dell'esperienza il giocatore si ferma, la vista si gira verso il corvo
// e il corvo spiega il rituale, una frase alla volta (F per andare avanti piu' in fretta).
// Finita l'introduzione la vista torna al giocatore, il testo sparisce e il rituale passa
// al primo obiettivo. Dopo, il corvo non parla piu' (a meno che "Talk After Intro" sia attivo:
// in quel caso ripete solo l'obiettivo attuale).
public class CrowGuide : Interactable
{
    [Header("Introduzione")]
    [SerializeField] bool playIntroOnStart = true;
    [TextArea(2, 4)]
    [SerializeField] string[] introLines =
    {
        "Cra! Finalmente sei arrivata, apprendista. Stanotte il bosco ti mette alla prova.",
        "Sul leggio ti aspetta il Grimorio. Aprilo: custodisce la ricetta del tuo primo incantesimo.",
        "Il primo ingrediente e' una Piuma di Gufo. Cercala nel bosco: brilla nel buio.",
        "Poi gettala nel calderone. Va', il bosco ti ascolta.",
    };
    [Tooltip("Secondi in cui la frase resta a schermo dopo essere stata scritta.")]
    [SerializeField] float lineHoldTime = 2.5f;
    [SerializeField] float lettersPerSecond = 40f;
    [Tooltip("Secondi per girare la vista verso il corvo (e per tornare indietro).")]
    [SerializeField] float turnTime = 1.2f;
    [Tooltip("Distanza (metri) a cui la vista si avvicina al corvo.")]
    [SerializeField] float closeUpDistance = 1.2f;
    [Tooltip("Altezza (metri) del punto guardato, sopra il centro del corvo. Nella Scene c'e' una sfera gialla che lo mostra.")]
    [SerializeField] float lookHeight = 0.1f;
    [Tooltip("Quanto (metri) la vista sta piu' in alto del corvo: cosi' lo guarda dall'alto e il lampione non lo copre.")]
    [SerializeField] float closeUpHeight = 0.4f;
    [Tooltip("Oggetto vuoto messo nella scena dove deve andare la vista. Se c'e', Close Up Distance e Close Up Height non contano.")]
    [SerializeField] Transform closeUpPoint;
    [Tooltip("Lo script che muove il giocatore. Se vuoto, vengono fermati da soli gli script del Player.")]
    [SerializeField] Behaviour playerController;

    [Header("Dopo l'introduzione")]
    [Tooltip("Se attivo, parlando con il corvo lui ripete l'obiettivo attuale.")]
    [SerializeField] bool talkAfterIntro = false;

    [Header("Testo")]
    [SerializeField] string speakerName = "Corvo";

    [Header("Movimento")]
    [SerializeField] float hopHeight = 0.15f;
    [SerializeField] float hopTime = 0.35f;
    [SerializeField] float turnSpeed = 6f;

    [Header("Suono (facoltativo)")]
    [SerializeField] AudioClip cawSound;

    bool introPlaying, introDone, hopping;
    string shown = "";
    float hideAt = float.MaxValue;
    AudioSource audioSource;
    Coroutine speaking;
    GUIStyle nameStyle, textStyle, hintStyle;

    public override bool CanInteract => base.CanInteract && introDone && talkAfterIntro;

    protected override void Awake()
    {
        base.Awake();
        if (cawSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.playOnAwake = false;
        }
    }

    IEnumerator Start()
    {
        yield return null; // aspetta che tutte le scene e la camera siano pronte
        if (playIntroOnStart) yield return Intro();
        else { introDone = true; CompleteStep(); }
    }

    public override void Interact()
    {
        string hint = RitualDirector.CurrentObjective;
        if (string.IsNullOrEmpty(hint)) return;
        if (speaking != null) StopCoroutine(speaking);
        speaking = StartCoroutine(SayOnce("Cra! " + hint + "."));
        Caw();
    }

    IEnumerator Intro()
    {
        introPlaying = true;

        Camera cam = null;
        while ((cam = Camera.main) == null) yield return null;

        // 1. Il giocatore si ferma.
        var stopped = StopPlayer(cam);

        // 2. La vista si gira verso il corvo e si avvicina.
        Transform view = cam.transform;
        Vector3 startPos = view.position;
        Quaternion startRot = view.rotation;
        Vector3 target = LookPoint();
        // Posizione ravvicinata: dalla parte del giocatore, alla stessa altezza del corvo (un po' sopra).
        Vector3 flat = startPos - target;
        flat.y = 0f;
        if (flat.sqrMagnitude < 0.001f) flat = transform.forward;
        Vector3 closePos = target + flat.normalized * closeUpDistance + Vector3.up * closeUpHeight;
        if (closeUpPoint != null) closePos = closeUpPoint.position;
        Quaternion toCrow = Quaternion.LookRotation(target - closePos);
        yield return Move(view, startPos, startRot, closePos, toCrow);

        // 3. Il corvo parla, una frase alla volta.
        foreach (var line in introLines)
        {
            Caw();
            if (!hopping) StartCoroutine(Hop());
            yield return Type(line);
            yield return WaitOrSkip(lineHoldTime);
        }
        shown = "";

        // 4. La vista torna dov'era e il giocatore e' di nuovo libero.
        yield return Move(view, view.position, view.rotation, startPos, startRot);
        foreach (var b in stopped) if (b != null) b.enabled = true;

        introPlaying = false;
        introDone = true;
        CompleteStep();
    }

    List<Behaviour> StopPlayer(Camera cam)
    {
        var list = new List<Behaviour>();
        if (playerController != null)
        {
            if (playerController.enabled) { playerController.enabled = false; list.Add(playerController); }
            return list;
        }
        // Ferma solo gli script scritti nel progetto (senza namespace), non quelli di Unity.
        foreach (var mb in cam.transform.root.GetComponentsInChildren<MonoBehaviour>())
        {
            if (mb == null || !mb.enabled || mb == this) continue;
            if (mb.GetType().Namespace != null) continue;
            mb.enabled = false;
            list.Add(mb);
        }
        return list;
    }

    IEnumerator Move(Transform view, Vector3 fromPos, Quaternion fromRot, Vector3 toPos, Quaternion toRot)
    {
        for (float t = 0; t < turnTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / turnTime);
            view.position = Vector3.Lerp(fromPos, toPos, k);
            view.rotation = Quaternion.Slerp(fromRot, toRot, k);
            yield return null;
        }
        view.position = toPos;
        view.rotation = toRot;
    }

    // Scrive la frase lettera per lettera; con F la mostra subito intera.
    IEnumerator Type(string line)
    {
        shown = "";
        hideAt = float.MaxValue;
        float delay = 1f / Mathf.Max(1f, lettersPerSecond);
        for (int i = 0; i < line.Length; i++)
        {
            if (InteractionSensor.PressedThisFrame) { shown = line; yield return null; break; }
            shown = line.Substring(0, i + 1);
            float t = 0f;
            while (t < delay) { t += Time.deltaTime; yield return null; }
        }
        shown = line;
    }

    IEnumerator WaitOrSkip(float seconds)
    {
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            if (InteractionSensor.PressedThisFrame) { yield return null; yield break; }
            yield return null;
        }
    }

    IEnumerator SayOnce(string line)
    {
        if (!hopping) StartCoroutine(Hop());
        yield return Type(line);
        hideAt = Time.time + lineHoldTime;
        speaking = null;
    }

    Vector3 LookPoint() => transform.position + Vector3.up * lookHeight;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(LookPoint(), 0.08f);
    }

    void Caw()
    {
        if (audioSource != null && cawSound != null) audioSource.PlayOneShot(cawSound);
    }

    IEnumerator Hop()
    {
        hopping = true;
        Vector3 start = transform.position;
        for (float t = 0; t < hopTime; t += Time.deltaTime)
        {
            transform.position = start + Vector3.up * hopHeight * Mathf.Sin(t / hopTime * Mathf.PI);
            yield return null;
        }
        transform.position = start;
        hopping = false;
    }

    void Update()
    {
        if (shown.Length > 0 && Time.time > hideAt) shown = "";
        if (shown.Length == 0 || Camera.main == null) return;

        // Mentre parla, il corvo si gira verso il giocatore (solo in orizzontale).
        Vector3 dir = Camera.main.transform.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * turnSpeed);
    }

    void OnGUI()
    {
        if (shown.Length == 0) return;

        if (nameStyle == null)
        {
            nameStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18, fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.6f, 0.85f, 1f) }
            };
            textStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20, wordWrap = true,
                normal = { textColor = new Color(0.92f, 0.95f, 1f) }
            };
            hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13, fontStyle = FontStyle.Italic, alignment = TextAnchor.LowerRight,
                normal = { textColor = new Color(0.7f, 0.75f, 0.8f) }
            };
        }

        float w = Mathf.Min(800, Screen.width * 0.8f);
        var box = new Rect((Screen.width - w) / 2, Screen.height - 150, w, 110);
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(box.x + 20, box.y + 10, w - 40, 26), speakerName, nameStyle);
        GUI.Label(new Rect(box.x + 20, box.y + 38, w - 40, 60), shown, textStyle);
        if (introPlaying)
            GUI.Label(new Rect(box.x, box.y, w - 14, box.height - 6), "[" + InteractionSensor.KeyLabel + "] avanti", hintStyle);
    }
}
