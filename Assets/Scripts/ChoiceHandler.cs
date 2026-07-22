using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChoiceHandler : MonoBehaviour
{
    public GameObject choicePanel;
    public Button choiceButtonPrefab;
    public Transform buttonParent;

    private List<Button> activeButtons = new List<Button>();

    // REMOVED: private DialogueManager dialogueManager; 

    void Awake()
    {
        // REMOVED: dialogueManager = DialogueManager.instance;
        
        if (choicePanel != null)
            choicePanel.SetActive(false);
    }

    public void ShowChoices(List<DialogueChoice> choices)
    {
        if (choicePanel == null || choiceButtonPrefab == null || choices == null)
            return;

        ClearChoices();

        foreach (var choice in choices)
        {
            Button btn = Instantiate(choiceButtonPrefab, buttonParent);
            TMP_Text btnText = btn.GetComponentInChildren<TMP_Text>();
            if (btnText != null)
                btnText.text = choice.choiceText;

            int choiceIndex = choices.IndexOf(choice);
            btn.onClick.AddListener(() =>
            {
                OnChoiceSelected(choiceIndex);
            });

            activeButtons.Add(btn);
        }

        choicePanel.SetActive(true);
    }

    private void OnChoiceSelected(int choiceIndex)
    {
        HideChoices();

        // FIX: Access the Singleton directly here
        if (DialogueManager.instance != null)
        {
            DialogueManager.instance.SelectChoice(choiceIndex);
        }
        else
        {
            Debug.LogError("DialogueManager Instance not found! Ensure DialogueManager is in the scene.");
        }
    }

    public void HideChoices()
    {
        foreach (var btn in activeButtons)
        {
            if (btn != null) Destroy(btn.gameObject);
        }
        activeButtons.Clear();
        if (choicePanel != null)
            choicePanel.SetActive(false);
    }

    public bool IsShowingChoices()
    {
        return choicePanel != null && choicePanel.activeSelf;
    }

    private void ClearChoices()
    {
        foreach (var btn in activeButtons)
        {
            if (btn != null) Destroy(btn.gameObject);
        }
        activeButtons.Clear();
    }
}