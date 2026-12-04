using UnityEngine;
using UnityEngine.SceneManagement;

// Mettere su un oggetto nella scena A3-Interaction.
// All'avvio carica le scene dell'A2 (ambiente + luci) se non sono gia' aperte,
// e rende attiva la scena delle luci. Basta doppio clic su A3-Interaction e Play.
public class A3SceneLoader : MonoBehaviour
{
    [SerializeField] string environmentScene = "A2-Environment";
    [SerializeField] string lightingScene = "A2-Lighting";

    // Start (non Awake): quando si preme Play, Unity carica prima tutte le scene gia' aperte
    // nell'editor; cosi' non le carichiamo una seconda volta.
    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        LoadIfNeeded(environmentScene);
        LoadIfNeeded(lightingScene);
        SetActiveIfLoaded();
    }

    void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void LoadIfNeeded(string sceneName)
    {
        if (!SceneManager.GetSceneByName(sceneName).isLoaded)
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == lightingScene) SceneManager.SetActiveScene(scene);
    }

    void SetActiveIfLoaded()
    {
        var s = SceneManager.GetSceneByName(lightingScene);
        if (s.isLoaded) SceneManager.SetActiveScene(s);
    }
}
