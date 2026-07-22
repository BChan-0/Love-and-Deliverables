using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public static SceneFader instance;

    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float fadeDuration = 1f;

    void Awake()
    {
        // --- Singleton Pattern ---
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // This is the key to making it persist
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // Subscribe to the sceneLoaded event when the object becomes active
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Unsubscribe when the object is deactivated
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // This method is called by the SceneManager after a new scene has finished loading
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // After a new scene loads, automatically fade in
        StartCoroutine(FadeIn());
    }
    
    /// <summary>
    /// Public method to be called from other scripts to start the scene change process.
    /// </summary>
    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeAndSwitchScene(sceneName));
    }

    private IEnumerator FadeAndSwitchScene(string sceneName)
    {
        // Fade out to black
        yield return StartCoroutine(FadeOut());
        
        // Load the new scene
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeOut()
    {
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Clamp01(timer / fadeDuration);
            fadeOverlay.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeOverlay.color = new Color(0, 0, 0, 1); // Ensure it's fully black
    }

    private IEnumerator FadeIn()
    {
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(timer / fadeDuration);
            fadeOverlay.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeOverlay.color = new Color(0, 0, 0, 0); // Ensure it's fully transparent
    }
}