using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneDebugger : MonoBehaviour
{
    void Start()
    {
        Debug.Log($"=== Scene Loaded: {SceneManager.GetActiveScene().name} ===");
        
        // Find all root objects (including DontDestroyOnLoad)
        // Updated for newer Unity versions
        var allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        
        Debug.Log("=== DontDestroyOnLoad Objects ===");
        foreach (var obj in allObjects)
        {
            if (obj.scene.name == "DontDestroyOnLoad" || obj.scene.name == null || obj.scene.name == "")
            {
                Debug.LogWarning($"Persisting Object: {obj.name} - Scene: {obj.scene.name}");
                
                // List all components
                var components = obj.GetComponents<Component>();
                foreach (var comp in components)
                {
                    Debug.Log($"  └─ Component: {comp.GetType().Name}");
                }
            }
        }
    }
}