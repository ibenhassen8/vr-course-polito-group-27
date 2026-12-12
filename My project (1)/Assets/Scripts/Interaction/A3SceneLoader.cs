using UnityEngine;
using UnityEngine.SceneManagement;


public class A3SceneLoader : MonoBehaviour
{
    [SerializeField] string environmentScene = "A2-Environment";
    [SerializeField] string lightingScene = "A2-Lighting";

  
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
