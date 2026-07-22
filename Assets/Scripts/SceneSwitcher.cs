using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SceneSwitcher : MonoBehaviour
{
    [Header("Select Scene to Load")]
    public string sceneToLoad;

    // This function can be called from a Button's OnClick
    public void LoadScene()
    {
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogWarning("Scene to load is not set!");
        }
    }
}

#if UNITY_EDITOR
// Custom editor for SceneSwitcher
[CustomEditor(typeof(SceneSwitcher))]
public class SceneSwitcherEditor : Editor
{
    public override void OnInspectorGUI()
    {
        SceneSwitcher switcher = (SceneSwitcher)target;

        // Get all scenes in Build Settings
        int sceneCount = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        string[] sceneNames = new string[sceneCount];
        for (int i = 0; i < sceneCount; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            sceneNames[i] = System.IO.Path.GetFileNameWithoutExtension(path);
        }

        // Current selected index
        int currentIndex = Mathf.Max(0, System.Array.IndexOf(sceneNames, switcher.sceneToLoad));

        // Draw the dropdown
        int newIndex = EditorGUILayout.Popup("Scene to Load", currentIndex, sceneNames);
        switcher.sceneToLoad = sceneNames[newIndex];

        // Optionally draw other fields if you have any
        DrawPropertiesExcluding(serializedObject, "sceneToLoad");

        serializedObject.ApplyModifiedProperties();
    }
}
#endif
