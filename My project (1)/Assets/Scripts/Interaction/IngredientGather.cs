using System.Collections;
using UnityEngine;

// INTERACTABLE 3 - Un ingrediente magico nel bosco (piuma, fungo, cristallo...).
// Reazione: l'ingrediente si solleva ruotando, si rimpicciolisce in una scia di scintille dorate
// e scompare: e' stato raccolto. Dopo non e' piu' interattivo.
public class IngredientGather : Interactable
{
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
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            transform.position = start + Vector3.up * riseHeight * Mathf.SmoothStep(0f, 1f, k);
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
            transform.localScale = startScale * (1f - k * k);
            yield return null;
        }
        gameObject.SetActive(false);
    }
}
