using UnityEngine;
using TMPro;

public class GameStateDisplay : MonoBehaviour
{
    [Header("Day Display")]
    public TMP_Text dayText;
    public string dayTextFormat = "Day {0}/{1}"; // Shows "Day 3/7"

    [Header("Affection Displays")]
    public TMP_Text character1Text;
    public TMP_Text character2Text;
    public TMP_Text character3Text;
    public TMP_Text character4Text;

    [Header("Character Names (must match GameStateManager)")]
    public string character1Name = "HUCP";
    public string character2Name = "HDAG";
    public string character3Name = "HUCG";
    public string character4Name = "CBE";

    [Header("Affection Display Format")]
    public string affectionFormat = "{0}: {1}"; // Shows "Alex: 15"
    public bool showHearts = false; // If true, shows "Alex: ♥♥♥♥♥"
    public int heartsPerPoint = 1; // 5 points = 5 hearts (or 1 heart if set to 5)

    [Header("Update Settings")]
    public bool updateEveryFrame = true; // Updates constantly
    public float updateInterval = 0.5f; // Update every 0.5 seconds (if not every frame)

    private float timeSinceLastUpdate = 0f;

    void Update()
    {
        if (GameStateManager.instance == null) return;

        if (updateEveryFrame)
        {
            UpdateDisplay();
        }
        else
        {
            timeSinceLastUpdate += Time.deltaTime;
            if (timeSinceLastUpdate >= updateInterval)
            {
                UpdateDisplay();
                timeSinceLastUpdate = 0f;
            }
        }
    }

    public void UpdateDisplay()
    {
        if (GameStateManager.instance == null) return;

        // Update Day
        if (dayText != null)
        {
            dayText.text = string.Format(dayTextFormat, 
                GameStateManager.instance.currentDay, 
                GameStateManager.instance.maxDays);
        }

        // Update Affection Scores
        UpdateAffectionText(character1Text, character1Name);
        UpdateAffectionText(character2Text, character2Name);
        UpdateAffectionText(character3Text, character3Name);
        UpdateAffectionText(character4Text, character4Name);
    }

    void UpdateAffectionText(TMP_Text textComponent, string characterName)
    {
        if (textComponent == null || string.IsNullOrEmpty(characterName)) return;

        int affection = GameStateManager.instance.GetAffection(characterName);

        if (showHearts)
        {
            int heartCount = affection / heartsPerPoint;
            string hearts = "";
            for (int i = 0; i < heartCount; i++)
            {
                hearts += "♥";
            }
            textComponent.text = string.Format(affectionFormat, characterName, hearts);
        }
        else
        {
            textComponent.text = string.Format(affectionFormat, characterName, affection);
        }
    }

    // Call this manually if you don't want auto-update
    public void RefreshDisplay()
    {
        UpdateDisplay();
    }
}