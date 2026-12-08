using System.Collections;
using UnityEngine;

// INTERACTABLE - Un ingrediente magico nel bosco (fungo, bacche, piuma...).
// Reazione: l'ingrediente si solleva ruotando, si rimpicciolisce in una scia di scintille
// e scompare nella bisaccia dell'apprendista. Poi si puo' gettare nel calderone.
public class IngredientGather : Interactable
{
    [Header("Ingrediente")]
    [Tooltip("Nome mostrato nel calderone, es. 'le Bacche di Ginepro'.")]
    [SerializeField] string ingredientName = "l'ingrediente";
    [Tooltip("Colore che l'ingrediente dara' alla pozione.")]
    [SerializeField] Color potionColor = new Color(0.65f, 0.25f, 1f);

    [Header("Raccolta")]
    [SerializeField] float riseHeight = 0.8f;
    [SerializeField] float duration = 1.5f;
    [SerializeField] float spinSpeed = 360f;
    [SerializeField] Color sparkleColor = new Color(1f, 0.85f, 0.4f);

    bool gathered;

    public override bool CanInteract => base.CanInteract && !gathered;

    public override void Interact()
    {
        if (gathered) return;
        gathered = true;
        SetHighlighted(false);
        StartCoroutine(Gather());
    }

    IEnumerator Gather()
    {
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;

        var trail = MagicFX.CreateBurst(transform, Vector3.zero, sparkleColor, 60, 0.3f, 1.5f, 0.03f, -0.1f);
        trail.transform.SetParent(null, true);
        trail.Play();
        Destroy(trail.gameObject, 3f);

        Vector3 start = transform.position;
        Vector3 startScale = transform.localScale;
        Quaternion startRot = transform.rotation;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            transform.position = start + Vector3.up * riseHeight * Mathf.SmoothStep(0f, 1f, k);
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
            transform.localScale = startScale * (1f - k * k);
            yield return null;
        }

        // Rimette forma e scala originali (servono quando verra' lanciato nel calderone), poi lo nasconde.
        transform.SetPositionAndRotation(start, startRot);
        transform.localScale = startScale;
        gameObject.SetActive(false);

        IngredientPouch.Add(new IngredientPouch.Item
        {
            name = ingredientName,
            color = potionColor,
            source = gameObject,
        });
        CompleteStep();
    }
}
