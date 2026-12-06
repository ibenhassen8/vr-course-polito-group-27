using System.Collections;
using UnityEngine;

// INTERACTABLE - Il Corvo, spirito guida.
// Reazione: il corvo si gira verso il giocatore, fa un piccolo salto sbattendo il corpo,
// gracchia (se c'e' un suono) e dice una frase, scritta lettera per lettera in basso allo schermo.
// Ogni interazione fa dire al corvo la frase successiva.
public class CrowGuide : Interactable
{
    [Header("Frasi del corvo (una per interazione)")]
    [TextArea(2, 4)]
    [SerializeField] string[] lines =
    {
        "Cra! Finalmente sei arrivata, apprendista. Stanotte il bosco ti mette alla prova.",
        "Il Grimorio sul leggio custodisce la ricetta. Aprilo, e leggi con attenzione.",
        "Gli ingredienti si nascondono lungo i sentieri. Cerca cio' che brilla nel buio.",
        "Quando avrai tutto, il calderone attende. Rispetta l'ordine, o il bosco se ne accorgera'.",
    };
    [SerializeField] string speakerName = "Corvo";
    [SerializeField] float lettersPerSecond = 40f;
    [SerializeField] float lineHoldTime = 4f;

    [Header("Movimento")]
    [SerializeField] float hopHeight = 0.15f;
    [SerializeField] float hopTime = 0.35f;
    [SerializeField] float turnSpeed = 6f;

    [Header("Suono (facoltativo)")]
    [SerializeField] AudioClip cawSound;

    int index;
    string shown = "";
    float hideAt;
    bool hopping;
    AudioSource audioSource;
    Coroutine typing;
    GUIStyle nameStyle, textStyle;

    protected override void Awake()
    {
        base.Awake();
        if (cawSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f; // suono 3D: viene dal corvo
            audioSource.playOnAwake = false;
        }
    }

    public override void Interact()
    {
        if (lines.Length == 0) return;

        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(Speak(lines[index]));
        index = (index + 1) % lines.Length;

        if (!hopping) StartCoroutine(Hop());
        if (audioSource != null) audioSource.PlayOneShot(cawSound);
    }

    IEnumerator Speak(string line)
    {
        shown = "";
        hideAt = float.MaxValue;
        float delay = 1f / Mathf.Max(1f, lettersPerSecond);
        foreach (char c in line)
        {
            shown += c;
            yield return new WaitForSeconds(delay);
        }
        hideAt = Time.time + lineHoldTime;
        typing = null;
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
        // Mentre parla, il corvo si gira lentamente a guardare il giocatore (solo in orizzontale).
        if (shown.Length == 0 || Camera.main == null) return;
        Vector3 dir = Camera.main.transform.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * turnSpeed);

        if (Time.time > hideAt) shown = "";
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
        }

        float w = Mathf.Min(800, Screen.width * 0.8f);
        var box = new Rect((Screen.width - w) / 2, Screen.height - 150, w, 110);
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(box.x + 20, box.y + 10, w - 40, 26), speakerName, nameStyle);
        GUI.Label(new Rect(box.x + 20, box.y + 38, w - 40, 70), shown, textStyle);
    }
}
