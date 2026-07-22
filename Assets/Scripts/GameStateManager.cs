using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using UnityEngine.SceneManagement;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager instance;

    [Header("Game Progress")]
    public int currentDay = 1;
    public int maxDays = 4;

    [Header("End Scene")]
    public string finalSceneName = "pre-end";

    [Header("Affection Scores")]
    public Dictionary<string, int> affectionScores = new Dictionary<string, int>();

    [Header("Admissions Results")]
    // Stores whether each club accepted the player
    public Dictionary<string, bool> admissionResults = new Dictionary<string, bool>();

    
    [Header("Choice History")]
    public List<ChoiceRecord> choiceHistory = new List<ChoiceRecord>();

    // Define characters
    public string[] romanticInterests;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            if (romanticInterests == null || romanticInterests.Length == 0)
            {
                Debug.LogWarning("No romantic interests set! Using defaults.");
                romanticInterests = new string[] { "HUCP", "HDAG", "HUCG", "CBE" };
            }
            
            InitializeAffectionScores();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void InitializeAffectionScores()
    {
        Debug.Log($"Initializing affection scores for {romanticInterests.Length} characters...");
        
        // Initialize all characters with 0 affection
        foreach (string character in romanticInterests)
        {
            if (!affectionScores.ContainsKey(character))
            {
                affectionScores[character] = 0;
                Debug.Log($"Added character: {character}");
            }
        }
        
        Debug.Log($"Total characters in affection system: {affectionScores.Count}");
    }

    #region Affection System

    // Change affection for a specific character
    public void ModifyAffection(string characterName, int amount)
    {
        if (affectionScores.ContainsKey(characterName))
        {
            affectionScores[characterName] += amount;
            Debug.Log($"{characterName} affection: {affectionScores[characterName]} ({amount:+#;-#;0})");
        }
        else
        {
            Debug.LogWarning($"Character '{characterName}' not found in affection system!");
        }
    }

    // Get current affection score for a character
    public int GetAffection(string characterName)
    {
        if (affectionScores.ContainsKey(characterName))
            return affectionScores[characterName];
        
        Debug.LogWarning($"Character '{characterName}' not found!");
        return 0;
    }

    // Set affection to a specific value (instead of adding/subtracting)
    public void SetAffection(string characterName, int value)
    {
        if (affectionScores.ContainsKey(characterName))
        {
            affectionScores[characterName] = value;
            Debug.Log($"{characterName} affection set to: {value}");
        }
    }

    #endregion

    #region Choice Tracking

    // Record a choice the player made
    public void RecordChoice(string dialogueLine, string choiceText, int day)
    {
        ChoiceRecord record = new ChoiceRecord
        {
            day = day,
            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            dialogueLine = dialogueLine,
            choiceText = choiceText
        };

        choiceHistory.Add(record);
        Debug.Log($"Choice recorded: Day {day} - {choiceText}");
    }

    // Get all choices made on a specific day
    public List<ChoiceRecord> GetChoicesByDay(int day)
    {
        return choiceHistory.FindAll(choice => choice.day == day);
    }

    // Check if player made a specific choice
    public bool MadeChoice(string choiceText)
    {
        return choiceHistory.Exists(choice => choice.choiceText == choiceText);
    }

    #endregion

    #region Day System

    // Advance to the next day
    // Advance to the next day. If we are already on the final day,
    // load the final scene instead of looping forever
    public void NextDay()
    {
        // If we still have days left
        if (currentDay < maxDays)
        {
            currentDay++;
            Debug.Log($"Day {currentDay} begins!");
        }
        else
        {
            Debug.Log("Final day reached! Loading final scene...");

            if (!string.IsNullOrEmpty(finalSceneName))
            {
                // go to final results / pre-end scene
                SceneManager.LoadScene(finalSceneName);
            }
            else
            {
                Debug.LogWarning("GameStateManager: finalSceneName is not set!");
            }
        }
    }

    // Set to a specific day (for testing or special events)
    public void SetDay(int day)
    {
        if (day >= 1 && day <= maxDays)
        {
            currentDay = day;
            Debug.Log($"Day set to: {currentDay}");
        }
    }

    // Check if it's the final day
    public bool IsFinalDay()
    {
        return currentDay >= maxDays;
    }

    #endregion

    #region Save/Load System

    // Save game state to a file
    public void SaveGame(string saveFileName = "savegame")
    {
        GameSaveData saveData = new GameSaveData
        {
            currentDay = this.currentDay,
            affectionScores = this.affectionScores,
            choiceHistory = this.choiceHistory,
            playerName = PlayerPrefs.GetString("PlayerName", "Player")
        };

        string json = JsonUtility.ToJson(saveData, true);
        string path = Path.Combine(Application.persistentDataPath, saveFileName + ".json");
        File.WriteAllText(path, json);

        Debug.Log($"Game saved to: {path}");
    }

    // Load game state from a file
    public void LoadGame(string saveFileName = "savegame")
    {
        string path = Path.Combine(Application.persistentDataPath, saveFileName + ".json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            GameSaveData saveData = JsonUtility.FromJson<GameSaveData>(json);

            this.currentDay = saveData.currentDay;
            this.affectionScores = saveData.affectionScores;
            this.choiceHistory = saveData.choiceHistory;
            PlayerPrefs.SetString("PlayerName", saveData.playerName);

            Debug.Log($"Game loaded from: {path}");
        }
        else
        {
            Debug.LogWarning($"Save file not found: {path}");
        }
    }

    // Export choice history to a text file for review
    public void ExportChoiceHistory(string fileName = "choice_history")
    {
        string path = Path.Combine(Application.persistentDataPath, fileName + ".txt");
        
        using (StreamWriter writer = new StreamWriter(path))
        {
            writer.WriteLine("=== CHOICE HISTORY ===");
            writer.WriteLine($"Player: {PlayerPrefs.GetString("PlayerName", "Player")}");
            writer.WriteLine($"Current Day: {currentDay}/{maxDays}");
            writer.WriteLine();

            writer.WriteLine("=== AFFECTION SCORES ===");
            foreach (var kvp in affectionScores)
            {
                writer.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
            writer.WriteLine();

            writer.WriteLine("=== CHOICES MADE ===");
            foreach (var choice in choiceHistory)
            {
                writer.WriteLine($"[Day {choice.day}] {choice.timestamp}");
                writer.WriteLine($"  Dialogue: {choice.dialogueLine}");
                writer.WriteLine($"  Choice: {choice.choiceText}");
                writer.WriteLine();
            }
        }

        Debug.Log($"Choice history exported to: {path}");
    }

    #endregion
    
    #region Admissions System

    // Save whether a club accepted the player.
    public void SetAdmissionResult(string clubKey, bool accepted)
    {
        if (string.IsNullOrEmpty(clubKey)) return;

        admissionResults[clubKey] = accepted;
        Debug.Log($"Admission result stored: {clubKey} accepted={accepted}");
    }

    // Get whether a club accepted the player.
    // Returns false if we don't have a record for this club.
    public bool GetAdmissionResult(string clubKey)
    {
        if (string.IsNullOrEmpty(clubKey)) return false;

        bool value;
        if (admissionResults != null && admissionResults.TryGetValue(clubKey, out value))
        {
            return value;
        }

        return false;
    }


    #endregion

    #region Helper Methods

    // Reset all game state (for new game)
    public void ResetGame()
    {
        currentDay = 1;
        choiceHistory.Clear();
        InitializeAffectionScores();
        Debug.Log("Game state reset!");
    }

    // Get the character with highest affection
    public string GetFavoriteCharacter()
    {
        string favorite = "";
        int highest = int.MinValue;

        foreach (var kvp in affectionScores)
        {
            if (kvp.Value > highest)
            {
                highest = kvp.Value;
                favorite = kvp.Key;
            }
        }

        return favorite;
    }

    #endregion
}

[System.Serializable]
public class ChoiceRecord
{
    public int day;
    public string timestamp;
    public string dialogueLine;
    public string choiceText;
}

[System.Serializable]
public class GameSaveData
{
    public int currentDay;
    public Dictionary<string, int> affectionScores;
    public List<ChoiceRecord> choiceHistory;
    public string playerName;
}