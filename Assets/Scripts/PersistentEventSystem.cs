using UnityEngine;
using UnityEngine.EventSystems;

public class PersistentEventSystem : MonoBehaviour
{
    private static PersistentEventSystem instance;

    void Awake()
    {
        // If an instance already exists and it's not this one
        if (instance != null && instance != this)
        {
            Debug.Log($"Destroying duplicate EventSystem on {gameObject.name}");
            Destroy(gameObject);
            return;
        }

        // Set this as the instance
        instance = this;
        
        // Make it persist across scenes
        DontDestroyOnLoad(gameObject);
        Debug.Log("EventSystem set to persist across scenes");
    }

    void OnDestroy()
    {
        // Clear the instance reference if this is being destroyed
        if (instance == this)
        {
            instance = null;
        }
    }
}