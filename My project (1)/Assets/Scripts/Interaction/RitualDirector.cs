using UnityEngine;

// Mettetelo su "Interaction System" (scena A3-Interaction).
// Mostra in alto a sinistra l'obiettivo del passo attuale del rituale.
// Il testo di ogni passo si cambia dall'Inspector.
public class RitualDirector : MonoBehaviour
{
    [Tooltip("Un obiettivo per ogni passo. Il passo 0 e' l'introduzione del corvo (vuoto = nessun testo).")]
    [TextArea(1, 2)]
    [SerializeField] string[] objectives =
    {
        "",
        "Apri il Grimorio sul leggio",
        "Trova la Piuma di Gufo nel bosco",
        "Getta la piuma nel calderone",
        "Il rituale e' iniziato. Il bosco ti ascolta.",
    };

    static RitualDirector instance;
    GUIStyle titleStyle, textStyle;

    public static string CurrentObjective
    {
        get
        {
            if (instance == null || instance.objectives.Length == 0) return "";
            int i = Mathf.Clamp(RitualProgress.Step, 0, instance.objectives.Length - 1);
            return instance.objectives[i];
        }
    }

    void Awake() => instance = this;

    void OnGUI()
    {
        string text = CurrentObjective;
        if (string.IsNullOrEmpty(text)) return;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14, fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.6f, 0.85f, 1f) }
            };
            textStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18, wordWrap = true,
                normal = { textColor = new Color(0.92f, 0.95f, 1f) }
            };
        }

        var box = new Rect(20, 20, 380, 64);
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(box.x + 12, box.y + 6, box.width - 24, 20), "Obiettivo", titleStyle);
        GUI.Label(new Rect(box.x + 12, box.y + 26, box.width - 24, 36), text, textStyle);
    }
}
