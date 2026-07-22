using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

// Handles dialogue flow, typing, choices, background fades, character sprites, and (after dialogue is finished) tells DayAdvancer to move to the next day / final scene
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;

    [Header("UI Elements")]
    public TMP_Text speakerText;
    public TMP_Text dialogueText;
    public GameObject dialoguePanel;
    public Image backgroundImage;
    public Image fadeOverlay;

    [Header("Typing Settings")]
    public float typingSpeed = 0.02f;

    [Header("Background Settings")]
    public float backgroundFadeSpeed = 2f;

    [Header("Choice System")]
    public ChoiceHandler choiceHandler;

    [Header("Dialogue Lines")]
    public List<DialogueLine> lines = new List<DialogueLine>();

    // Internal state
    private int index = 0;                 // Current line index
    private bool isTyping = false;         // True while text is being typed out letter-by-letter
    private bool isProcessingLine = false; // True while a line is being processed
    private string fullLineText = "";      // Cached full line text for instant-complete
    private Coroutine lineProcessingCoroutine;

    // Whether we've completely finished this dialogue sequence
    private bool dialogueFinished = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    void Start()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (fadeOverlay != null) fadeOverlay.color = new Color(0, 0, 0, 0);
    }

    void Update()
    {
        // Handle advancing dialogue and, once finished, advancing the day with the space bar.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // If choices are currently showing, ignore space (choices are chosen via buttons).
            if (choiceHandler != null && choiceHandler.IsShowingChoices())
                return;

            // If text is still typing, complete it instantly instead of starting a new line.
            if (isTyping)
            {
                CompleteTyping();
                return;
            }

            // If dialogue for this scene is not finished yet, go to the next line.
            if (!dialogueFinished)
            {
                // Only start a new line if we are not already in the middle of processing one.
                if (!isProcessingLine)
                {
                    NextLine();
                }
            }
            else
            {
                // Dialogue is finished: now let DayAdvancer move to the next day or final scene.
                DayAdvancer advancer = FindFirstObjectByType<DayAdvancer>();
                if (advancer != null)
                {
                    advancer.AdvanceDay();
                }
                else
                {
                    Debug.LogWarning("DialogueManager: No DayAdvancer found in the scene when trying to advance the day.");
                }
            }
        }
    }

    // Instantly finish typing the current line.
    void CompleteTyping()
    {
        isTyping = false;
    }

    // Public entry point to advance to the next line of dialogue.
    public void NextLine()
    {
        // Stop any previous line coroutine to ensure a clean start.
        if (lineProcessingCoroutine != null)
        {
            StopCoroutine(lineProcessingCoroutine);
        }

        lineProcessingCoroutine = StartCoroutine(ProcessLine());
    }

    // Master coroutine 
    IEnumerator ProcessLine()
    {
        // Lock the system until the line is done
        isProcessingLine = true;

        // If out of lines, end the dialogue.
        if (index >= lines.Count)
        {
            EndDialogue();
            yield break;
        }

        if (!dialoguePanel.activeSelf) dialoguePanel.SetActive(true);

        DialogueLine line = lines[index];

        if (line.advanceDay && GameStateManager.instance != null)
        {
            GameStateManager.instance.NextDay();
        }

        string playerName = PlayerPrefs.GetString("PlayerName", "Player");

        if (speakerText != null)
        {
            speakerText.text = (line.speaker == "<player>") ? playerName : line.speaker;
        }

        // Replace <player> placeholder in dialogue text.
        fullLineText = (line.text ?? "").Replace("<player>", playerName);

        if (CharacterDisplayManager.instance != null)
        {
            CharacterDisplayManager.instance.UpdateCharacter(line.characterSprite, line.enterAnimation);
        }

        if (line.background != null && backgroundImage != null && line.background != backgroundImage.sprite)
        {
            yield return StartCoroutine(FadeBackground(line.background));
        }

        yield return StartCoroutine(TypeLine(fullLineText));

        HandlePostLineLogic();
    }

    // Types out each character one by one.
    IEnumerator TypeLine(string lineText)
    {
        isTyping = true;
        if (dialogueText != null) dialogueText.text = "";

        foreach (char c in lineText)
        {
            if (!isTyping)
            {
                break;
            }

            if (dialogueText != null)
                dialogueText.text += c;

            yield return new WaitForSeconds(typingSpeed);
        }

        // After the loop, ensure full text is always displayed.
        if (dialogueText != null)
            dialogueText.text = fullLineText;

        isTyping = false;
    }

    // Handles what happens after a line is fully displayed
    void HandlePostLineLogic()
    {
        DialogueLine line = lines[index];

        if (line.changeScene && !string.IsNullOrEmpty(line.sceneToLoad))
        {
            if (SceneFader.instance != null)
            {
                SceneFader.instance.FadeToScene(line.sceneToLoad);
            }
            else
            {
                SceneManager.LoadScene(line.sceneToLoad);
            }

            isProcessingLine = false; 
            return;
        }

        if (line.showChoices && line.choices != null && line.choices.Count > 0)
        {
            // Let ChoiceHandler draw the buttons, record choices, etc.
            if (choiceHandler != null)
                choiceHandler.ShowChoices(line.choices);
        }
        else
        {
            if (line.nextLineIndex >= 0 && line.nextLineIndex < lines.Count)
            {
                index = line.nextLineIndex;
            }
            else
            {
                index++;
            }

            isProcessingLine = false;
        }
    }

    // Fades the background image to a new sprite using fadeOverlay.
    IEnumerator FadeBackground(Sprite newBG)
    {
        if (fadeOverlay == null || backgroundImage == null)
        {
            if (backgroundImage != null) backgroundImage.sprite = newBG;
            yield break;
        }

        // Fade to black
        for (float t = 0; t < 1; t += Time.deltaTime * backgroundFadeSpeed)
        {
            fadeOverlay.color = new Color(0, 0, 0, t);
            yield return null;
        }

        fadeOverlay.color = new Color(0, 0, 0, 1);
        backgroundImage.sprite = newBG;

        // Fade from black
        for (float t = 1; t > 0; t -= Time.deltaTime * backgroundFadeSpeed)
        {
            fadeOverlay.color = new Color(0, 0, 0, t);
            yield return null;
        }

        fadeOverlay.color = new Color(0, 0, 0, 0);
    }

    // Applies affection changes, records the choice, and either changes scene or moves to next line
    public void SelectChoice(int choiceIndex)
    {
        if (index < 0 || index >= lines.Count) return;
        DialogueLine line = lines[index];
        if (line.choices == null || choiceIndex < 0 || choiceIndex >= line.choices.Count) return;

        if (choiceHandler != null)
            choiceHandler.HideChoices();

        DialogueChoice choice = line.choices[choiceIndex];

        // Record choice + affection changes
        if (GameStateManager.instance != null)
        {
            GameStateManager.instance.RecordChoice(line.text, choice.choiceText, GameStateManager.instance.currentDay);
            foreach (var affectionChange in choice.affectionChanges)
            {
                GameStateManager.instance.ModifyAffection(affectionChange.characterName, affectionChange.affectionAmount);
            }
        }

        // Scene change from choice
        if (choice.changeScene && !string.IsNullOrEmpty(choice.sceneToLoad))
        {
            if (SceneFader.instance != null)
            {
                SceneFader.instance.FadeToScene(choice.sceneToLoad);
            }
            else
            {
                SceneManager.LoadScene(choice.sceneToLoad);
            }
            return;
        }

        // Jump to a specific line or just continue
        if (choice.nextLineIndex >= 0 && choice.nextLineIndex < lines.Count)
        {
            index = choice.nextLineIndex;
        }
        else
        {
            index++;
        }

        isProcessingLine = false;
        NextLine();
    }

    // Ends the dialogue sequence
    void EndDialogue()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        isProcessingLine = false;
        dialogueFinished = true;
    }
}

[System.Serializable]
public class DialogueLine
{
    [TextArea(3, 10)]
    public string text;
    public string speaker;

    [Header("Visuals")]
    public Sprite background;
    public Sprite characterSprite; // The character sprite to show
    public bool enterAnimation;

    [Header("Scene Management")]
    public bool changeScene;
    public string sceneToLoad;

    [Header("Choices")]
    public bool showChoices;
    public List<DialogueChoice> choices;

    [Header("Logic")]
    public int nextLineIndex = -1;
    public bool advanceDay = false;
}
