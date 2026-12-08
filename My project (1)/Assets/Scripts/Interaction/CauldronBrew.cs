using System.Collections;
using UnityEngine;

// INTERACTABLE - Il Calderone.
// Senza ingredienti: un piccolo sbuffo grigio, la pozione non cambia.
// Con un ingrediente raccolto: l'apprendista lo getta nel calderone (vola dalla sua mano
// con un arco), la pozione fa uno schizzo e cambia gradualmente nel colore di quell'ingrediente,
// mentre sale il fumo.
public class CauldronBrew : Interactable
{
    [Tooltip("Il renderer del liquido (l'oggetto Potion).")]
    [SerializeField] Renderer potion;
    [SerializeField] float emissionIntensity = 2f;
    [SerializeField] float blendTime = 1.2f;
    [SerializeField] Vector3 smokeOffset = new Vector3(0f, 0.6f, 0f);

    [Header("Lancio dell'ingrediente")]
    [SerializeField] float throwTime = 0.8f;
    [SerializeField] float throwArc = 0.8f;
    [Tooltip("Se l'ingrediente e' troppo grande o piccolo in volo, regolate questo valore.")]
    [SerializeField] float thrownScale = 1f;

    [Header("Testi del prompt")]
    [SerializeField] string promptEmpty = "Ti serve un ingrediente";
    [SerializeField] string promptThrow = "Getta {0} nel calderone";

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    Material potionMat;
    bool brewing;

    public override string Prompt
    {
        get
        {
            var next = IngredientPouch.Peek;
            return next == null ? promptEmpty : string.Format(promptThrow, next.name);
        }
    }

    protected override void Awake()
    {
        base.Awake();
        if (potion != null)
        {
            potionMat = potion.material;
            potionMat.EnableKeyword("_EMISSION");
        }
    }

    public override void Interact()
    {
        if (brewing || potionMat == null) return;

        var item = IngredientPouch.Take();
        if (item == null)
        {
            // Nessun ingrediente: il calderone sbuffa a vuoto.
            var puff = MagicFX.CreateBurst(transform, smokeOffset, new Color(0.5f, 0.5f, 0.5f), 12, 0.3f, 1.2f, 0.15f, -0.05f);
            puff.Play();
            Destroy(puff.gameObject, 2f);
            return;
        }

        StartCoroutine(ThrowAndBrew(item));
    }

    IEnumerator ThrowAndBrew(IngredientPouch.Item item)
    {
        brewing = true;

        // 1. L'ingrediente vola dalla mano dell'apprendista al centro del calderone.
        Vector3 target = (potion != null ? potion.bounds.center : transform.position + smokeOffset);
        var cam = Camera.main;
        Vector3 from = cam != null
            ? cam.transform.position + cam.transform.forward * 0.5f - cam.transform.up * 0.25f
            : target + Vector3.up;

        GameObject flying = MakeFlyingCopy(item.source);
        if (flying != null)
        {
            Vector3 scale = flying.transform.localScale;
            for (float t = 0; t < throwTime; t += Time.deltaTime)
            {
                float k = t / throwTime;
                flying.transform.position = Vector3.Lerp(from, target, k) + Vector3.up * throwArc * Mathf.Sin(k * Mathf.PI);
                flying.transform.Rotate(Vector3.right, 540f * Time.deltaTime, Space.Self);
                flying.transform.localScale = scale * Mathf.Lerp(1f, 0.6f, k);
                yield return null;
            }
            Destroy(flying);
        }

        // 2. Schizzo e fumo del colore dell'ingrediente.
        Color c = item.color;
        var splash = MagicFX.CreateBurst(transform, transform.InverseTransformPoint(target), c, 50, 1.2f, 0.8f, 0.04f, 0.6f);
        splash.transform.localScale = InverseScale();
        splash.Play();
        Destroy(splash.gameObject, 2f);

        var smoke = MagicFX.CreateBurst(transform, smokeOffset, c, 40, 0.6f, 2.5f, 0.25f, -0.05f);
        smoke.Play();
        Destroy(smoke.gameObject, 4f);

        // 3. La pozione cambia colore gradualmente.
        Color startBase = potionMat.GetColor(BaseColorId);
        Color startEmission = potionMat.GetColor(EmissionId);
        Color endBase = c * 0.25f; endBase.a = 1f;
        Color endEmission = c * emissionIntensity;
        for (float t = 0; t < blendTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / blendTime);
            potionMat.SetColor(BaseColorId, Color.Lerp(startBase, endBase, k));
            potionMat.SetColor(EmissionId, Color.Lerp(startEmission, endEmission, k));
            yield return null;
        }
        potionMat.SetColor(BaseColorId, endBase);
        potionMat.SetColor(EmissionId, endEmission);
        brewing = false;
        CompleteStep();
    }

    // Copia solo l'aspetto dell'ingrediente raccolto (niente script ne' collider).
    GameObject MakeFlyingCopy(GameObject source)
    {
        if (source == null) return null;
        var copy = Instantiate(source);
        foreach (var mb in copy.GetComponentsInChildren<MonoBehaviour>(true)) DestroyImmediate(mb);
        foreach (var col in copy.GetComponentsInChildren<Collider>(true)) DestroyImmediate(col);
        copy.transform.localScale = source.transform.lossyScale * thrownScale;
        copy.SetActive(true);
        return copy;
    }

    Vector3 InverseScale()
    {
        var s = transform.lossyScale;
        return new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
    }
}
