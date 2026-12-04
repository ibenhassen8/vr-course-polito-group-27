using System.Collections;
using UnityEngine;

// INTERACTABLE 2 - Il Calderone.
// Reazione: la pozione cambia colore (verde -> viola -> oro -> ...), con una sfumatura graduale,
// e dal calderone sale uno sbuffo di fumo del nuovo colore.
public class CauldronBrew : Interactable
{
    [Tooltip("Il renderer del liquido (l'oggetto Potion).")]
    [SerializeField] Renderer potion;
    [SerializeField] Color[] brewColors =
    {
        new Color(0.16f, 1f, 0.43f),  // verde
        new Color(0.65f, 0.25f, 1f),  // viola
        new Color(1f, 0.75f, 0.2f),   // oro
    };
    [SerializeField] float emissionIntensity = 2f;
    [SerializeField] float blendTime = 1.2f;
    [SerializeField] Vector3 smokeOffset = new Vector3(0f, 0.6f, 0f);

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    Material potionMat;
    int index;
    bool brewing;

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
        if (brewing || potionMat == null || brewColors.Length == 0) return;
        index = (index + 1) % brewColors.Length;
        StartCoroutine(Brew(brewColors[index]));
    }

    IEnumerator Brew(Color target)
    {
        brewing = true;

        var smoke = MagicFX.CreateBurst(transform, smokeOffset, target, 40, 0.6f, 2.5f, 0.25f, -0.05f);
        smoke.Play();
        Destroy(smoke.gameObject, 4f);

        Color startBase = potionMat.GetColor(BaseColorId);
        Color startEmission = potionMat.GetColor(EmissionId);
        Color endBase = target * 0.25f; endBase.a = 1f;
        Color endEmission = target * emissionIntensity;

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
    }
}
