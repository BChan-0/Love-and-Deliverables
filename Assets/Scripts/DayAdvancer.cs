using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DayAdvancer : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text dayText;

    [Header("End Scene")]
    // Name of the scene you want to go to after the last day
    public string endResultsSceneName = "pre-end";

    void Start()
    {
        if (GameStateManager.instance != null)
        {
            UpdateDayText();
        }
    }

    // Call this once at the end of the evening after all dialogue is done.
    public void AdvanceDay()
    {
        if (GameStateManager.instance == null)
        {
            Debug.LogError("DayAdvancer: GameStateManager.instance is null!");
            return;
        }

        Debug.Log($"AdvanceDay called. Day={GameStateManager.instance.currentDay}/{GameStateManager.instance.maxDays}");

        // If already on the final day, go to the final scene
        if (GameStateManager.instance.IsFinalDay())
        {
            Debug.Log("DayAdvancer: Final day reached, loading end results scene...");

            if (!string.IsNullOrEmpty(endResultsSceneName))
            {
                SceneManager.LoadScene(endResultsSceneName);
            }
            else
            {
                Debug.LogWarning("DayAdvancer: endResultsSceneName is not set!");
            }

            return;
        }

        GameStateManager.instance.NextDay();
        UpdateDayText();
    }

    void UpdateDayText()
    {
        if (dayText != null && GameStateManager.instance != null)
        {
            dayText.text = $"Day {GameStateManager.instance.currentDay}/{GameStateManager.instance.maxDays}";
        }
    }

    public void SaveGame()
    {
        if (GameStateManager.instance != null)
            GameStateManager.instance.SaveGame();
    }

    public void LoadGame()
    {
        if (GameStateManager.instance != null)
        {
            GameStateManager.instance.LoadGame();
            UpdateDayText();
        }
    }

    public void ExportChoices()
    {
        if (GameStateManager.instance != null)
            GameStateManager.instance.ExportChoiceHistory();
    }
}
