using UnityEngine;
using UnityEngine.InputSystem;

// SENSE + SIGNAL + INVOKE.
// Lancia un raggio dal centro della camera; se colpisce un Interactable lo illumina,
// mostra il prompt e, alla pressione del tasto (nuovo Input System), chiama Interact().
// Lavora solo con il contratto Interactable: nessun controllo sul tipo, sui tag o sui nomi.
public class InteractionSensor : MonoBehaviour
{
    [Tooltip("Camera da cui parte il raggio. Se vuota usa Camera.main (quella del Player).")]
    [SerializeField] Camera sourceCamera;
    [SerializeField] float range = 3f;
    [SerializeField] LayerMask layers = ~0;

    [Header("Input (nuovo Input System)")]
    [Tooltip("Tasto per interagire, es. f, q, r. Si cambia qui senza toccare il codice.")]
    [SerializeField] string interactKey = "f";
    InputAction interactAction;

    // Il tasto scelto, in maiuscolo, per i testi a schermo (es. "F").
    public static string KeyLabel { get; private set; } = "F";
    // Vero nel fotogramma in cui il giocatore preme il tasto di interazione.
    public static bool PressedThisFrame => pressedFrame == Time.frameCount;
    static int pressedFrame = -1;

    Interactable current;
    readonly RaycastHit[] hits = new RaycastHit[16];
    GUIStyle promptStyle;

    void OnEnable()
    {
        string key = string.IsNullOrWhiteSpace(interactKey) ? "f" : interactKey.Trim().ToLower();
        KeyLabel = key.ToUpper();
        interactAction = new InputAction("Interact", InputActionType.Button);
        interactAction.AddBinding("<Keyboard>/" + key);
        interactAction.AddBinding("<Mouse>/leftButton");
        interactAction.performed += OnInteract;
        interactAction.Enable();
    }

    void OnDisable()
    {
        interactAction.performed -= OnInteract;
        interactAction.Disable();
        SetCurrent(null);
    }

    void Update()
    {

        var cam = sourceCamera != null ? sourceCamera : Camera.main;
        if (cam == null) { SetCurrent(null); return; }

        Interactable found = null;
        var ray = new Ray(cam.transform.position, cam.transform.forward);
        Transform self = cam.transform.root; // il Player e tutto quello che porta con se' (es. una lanterna)

        // Prende il primo oggetto colpito che NON appartiene al giocatore.
        int n = Physics.RaycastNonAlloc(ray, hits, range, layers, QueryTriggerInteraction.Collide);
        float best = float.MaxValue;
        for (int i = 0; i < n; i++)
        {
            var h = hits[i];
            if (h.collider.transform.IsChildOf(self)) continue;
            if (h.distance < best)
            {
                best = h.distance;
                found = h.collider.GetComponentInParent<Interactable>();
            }
        }

        if (found != null && !found.CanInteract) found = null;
        SetCurrent(found);
    }

    void SetCurrent(Interactable next)
    {
        if (current == next) return;
        if (current != null) current.SetHighlighted(false);
        current = next;
        if (current != null) current.SetHighlighted(true);
    }

    void OnInteract(InputAction.CallbackContext _)
    {
        pressedFrame = Time.frameCount;
        if (current != null && current.CanInteract)
            current.Interact();
    }

    // Mirino al centro dello schermo + prompt solo quando si punta un oggetto interattivo.
    void OnGUI()
    {
        if (promptStyle == null)
            promptStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.85f, 0.95f, 1f) }
            };

        float cx = Screen.width / 2f, cy = Screen.height / 2f;
        bool on = current != null;
        float size = on ? 10f : 4f;
        GUI.color = on ? new Color(0.6f, 0.9f, 1f, 0.95f) : new Color(1f, 1f, 1f, 0.5f);
        GUI.DrawTexture(new Rect(cx - size / 2, cy - size / 2, size, size), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (on)
            GUI.Label(new Rect(0, cy + 30, Screen.width, 30), "[" + KeyLabel + "]  " + current.Prompt, promptStyle);
    }
}
