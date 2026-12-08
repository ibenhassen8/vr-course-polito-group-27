using System.Collections.Generic;
using UnityEngine;

// CONTRATTO CONDIVISO (base class).
// Il sensore conosce solo questa classe: non sa se sta guardando un libro, un calderone o un ingrediente.
// Per aggiungere un nuovo oggetto interattivo basta creare una nuova classe che eredita da Interactable:
// il codice del sensore non cambia.
public abstract class Interactable : MonoBehaviour
{
    [Header("Testo mostrato quando il giocatore guarda l'oggetto")]
    [SerializeField] string prompt = "Interagisci";

    [Header("Segnale visivo (glow)")]
    [Tooltip("Renderer che si illuminano quando l'oggetto e' puntato. Se vuoto: tutti i renderer figli.")]
    [SerializeField] List<Renderer> highlightRenderers = new List<Renderer>();
    [SerializeField] Color highlightColor = new Color(0.55f, 0.85f, 1f);
    [SerializeField, Range(0f, 2f)] float highlightIntensity = 0.35f;

    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
    readonly List<Material> highlightMaterials = new List<Material>();
    readonly List<Color> originalEmission = new List<Color>();
    readonly List<bool> originalKeyword = new List<bool>();
    bool highlighted;

    [Header("Percorso del rituale")]
    [Tooltip("Da quale passo del rituale l'oggetto diventa interattivo (0 = subito).")]
    [SerializeField] int availableFromStep = 0;
    [Tooltip("Quale passo completa questo oggetto (-1 = nessuno). Completandolo, il rituale passa al successivo.")]
    [SerializeField] int completesStep = -1;

    public virtual string Prompt => prompt;

    // Interattivo solo se attivo e se il rituale e' arrivato al suo passo.
    public virtual bool CanInteract => isActiveAndEnabled && RitualProgress.Step >= availableFromStep;

    // Le sottoclassi la chiamano quando il giocatore ha completato il loro passo.
    protected void CompleteStep()
    {
        if (completesStep >= 0) RitualProgress.Reach(completesStep + 1);
    }

    // Il metodo chiamato dal sensore. Ogni sottoclasse decide la propria reazione.
    public abstract void Interact();

    protected virtual void Awake()
    {
        if (highlightRenderers.Count == 0)
            highlightRenderers.AddRange(GetComponentsInChildren<Renderer>(true));

        foreach (var r in highlightRenderers)
        {
            if (r == null) continue;
            foreach (var m in r.materials) // istanze: non modifica i materiali del progetto
            {
                highlightMaterials.Add(m);
                originalKeyword.Add(m.IsKeywordEnabled("_EMISSION"));
                originalEmission.Add(m.HasProperty(EmissionId) ? m.GetColor(EmissionId) : Color.black);
            }
        }
    }

    // Chiamato dal sensore quando il giocatore inizia o smette di puntare l'oggetto.
    public void SetHighlighted(bool on)
    {
        if (highlighted == on) return;
        highlighted = on;

        for (int i = 0; i < highlightMaterials.Count; i++)
        {
            var m = highlightMaterials[i];
            if (!m.HasProperty(EmissionId)) continue;

            if (on)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor(EmissionId, originalEmission[i] + highlightColor * highlightIntensity);
            }
            else
            {
                m.SetColor(EmissionId, originalEmission[i]);
                if (!originalKeyword[i]) m.DisableKeyword("_EMISSION");
            }
        }
    }

    protected virtual void OnDisable() => SetHighlighted(false);
}
