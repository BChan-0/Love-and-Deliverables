using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A single affection change applied when a choice is selected:
/// e.g. +2 HUCP, -1 HDAG, etc.
/// </summary>
[System.Serializable]
public class AffectionChange
{
    [Tooltip("Character/club name matching GameStateManager.affectionScores key (e.g. HUCP, HDAG, HUCG, CBE).")]
    public string characterName;

    [Tooltip("How much to add/subtract from this character's affection when this choice is picked.")]
    public int affectionAmount;
}

/// <summary>
/// A single dialogue choice that can:
/// - Show some text on a button
/// - Jump to another line
/// - Optionally change scene
/// - Apply affection changes via AffectionChange entries
/// </summary>
[System.Serializable]
public class DialogueChoice
{
    [TextArea(2, 4)]
    [Tooltip("Text that appears on the choice button.")]
    public string choiceText;

    [Header("Navigation")]
    [Tooltip("Index of the next dialogue line to jump to. -1 means: just go to the next line in order.")]
    public int nextLineIndex = -1;

    [Tooltip("If true, this choice will immediately change the scene instead of continuing dialogue.")]
    public bool changeScene;

    [Tooltip("Name of the scene to load if changeScene is true.")]
    public string sceneToLoad;

    [Header("Affection Changes")]
    [Tooltip("List of affection changes that happen when this choice is selected.")]
    public List<AffectionChange> affectionChanges = new List<AffectionChange>();
}

