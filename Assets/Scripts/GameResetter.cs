using UnityEngine;
using UnityEngine.SceneManagement;

public class GameResetter : MonoBehaviour
{
    public void ResetGame()
    {
        Debug.Log("Starting game reset...");
        
        // Clear PlayerPrefs
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("PlayerPrefs cleared");
        
        // Destroy persistent objects first
        DestroyPersistentObjects();
        
        // Clear static data from singletons
        ClearStaticData();
        
        // Reload the scene
        Debug.Log("Reloading scene...");
        SceneManager.LoadScene(0); 
    }
    
    private void ClearStaticData()
    {
        // Reset Dialogue singleton
        if (Dialogue.instance != null)
        {
            Dialogue.instance.StopSpeaking();
            Dialogue.instance.isWaitingForUserInput = false;
        }
        
        // Reset DialogueManager singleton
        if (DialogueManager.instance != null)
        {
            DialogueManager.instance.StopAllCoroutines();
        }
    }
    
    private void DestroyPersistentObjects()
    {
        // CRITICAL: Destroy GameStateManager if it uses DontDestroyOnLoad
        if (GameStateManager.instance != null)
        {
            Debug.Log("Destroying GameStateManager");
            Destroy(GameStateManager.instance.gameObject);
        }
        
        // Destroy DialogueManager if it persists
        if (DialogueManager.instance != null)
        {
            Debug.Log("Destroying DialogueManager");
            Destroy(DialogueManager.instance.gameObject);
        }
        
        // Destroy Dialogue if it persists
        if (Dialogue.instance != null)
        {
            Debug.Log("Destroying Dialogue");
            Destroy(Dialogue.instance.gameObject);
        }
        
        // Destroy PersistentEventSystem
        PersistentEventSystem persistentES = FindFirstObjectByType<PersistentEventSystem>();
        if (persistentES != null)
        {
            Debug.Log("Destroying PersistentEventSystem");
            Destroy(persistentES.gameObject);
        }
        
        // Destroy CharacterDisplayManager if it persists
        if (CharacterDisplayManager.instance != null)
        {
            Debug.Log("Destroying CharacterDisplayManager");
            Destroy(CharacterDisplayManager.instance.gameObject);
        }
        
        // Destroy SceneFader if it persists
        if (SceneFader.instance != null)
        {
            Debug.Log("Destroying SceneFader");
            Destroy(SceneFader.instance.gameObject);
        }
    }
}