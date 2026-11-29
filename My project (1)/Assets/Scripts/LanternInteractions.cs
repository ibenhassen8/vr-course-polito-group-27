#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

using UnityEngine;

public class LanternInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [Tooltip("Distance at which the pickup message appears.")]
    public float distanzaInterazione = 3f;

    public string messaggioRaccogli =
        "Premi E per raccogliere la lanterna";

    public string messaggioLascia =
        "Premi E per lasciare la lanterna";

    [Header("Held Position")]
    [Tooltip("Position of the lantern relative to the camera.")]
    public Vector3 posizioneTenuta =
        new Vector3(0.45f, -0.35f, 0.65f);

    [Tooltip("Rotation of the lantern relative to the camera.")]
    public Vector3 rotazioneTenuta = Vector3.zero;

    Transform giocatore;
    Transform genitoreOriginale;
    Rigidbody rb;

    bool vicino;
    bool raccolta;

    GUIStyle stileMessaggio;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        genitoreOriginale = transform.parent;
    }

    void Update()
    {
        if (giocatore == null && Camera.main != null)
            giocatore = Camera.main.transform;

        if (giocatore == null) return;

        if (raccolta){
            if (PremutoE())
            {
                LasciaLanterna();
                return;
            }

            transform.position =
            giocatore.TransformPoint(posizioneTenuta);

            transform.rotation =
                giocatore.rotation * Quaternion.Euler(rotazioneTenuta);

            return;
        }

        vicino = Vector3.Distance(
            giocatore.position,
            transform.position
        ) <= distanzaInterazione;

        if (vicino && PremutoE())
            RaccogliLanterna();
    }

    bool PremutoE()
    {
        #if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               Keyboard.current.eKey.wasPressedThisFrame;
        #else
        return Input.GetKeyDown(KeyCode.E);
        #endif
    }

    void RaccogliLanterna()
    {
        raccolta = true;

        rb.isKinematic = true;
        rb.useGravity = false;

        transform.SetParent(giocatore);

        transform.localPosition = posizioneTenuta;
        transform.localRotation =
            Quaternion.Euler(rotazioneTenuta);
    }

    void LasciaLanterna()
    {
        raccolta = false;

        transform.SetParent(genitoreOriginale, true);

        rb.isKinematic = false;
        rb.useGravity = true;
    }

    void OnGUI()
    {
        if (!vicino && !raccolta) return;

        if (stileMessaggio == null){
            stileMessaggio = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                alignment = TextAnchor.MiddleCenter,
                normal =
                {
                    textColor = new Color(0.85f, 0.95f, 1f)
                }
            };
        }

        if (raccolta)
        {
            GUIStyle stileLascia = new GUIStyle(stileMessaggio)
            {
                fontSize = 16,
                alignment = TextAnchor.MiddleLeft
            };

            Rect r = new Rect(
                20,
                Screen.height - 55,
                300,
                35
            );

            GUI.Label(r, messaggioLascia, stileLascia);
            return;
        }

        Rect rettangolo = new Rect(
            0,
            Screen.height * 0.75f,
            Screen.width,
            50
        );

        GUI.color = new Color(0, 0, 0, 0.5f);

        GUI.DrawTexture(
            new Rect(
                Screen.width * 0.25f,
                rettangolo.y,
                Screen.width * 0.5f,
                rettangolo.height
            ),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;
        GUI.Label(rettangolo, messaggioRaccogli, stileMessaggio);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            distanzaInterazione
        );
    }
}