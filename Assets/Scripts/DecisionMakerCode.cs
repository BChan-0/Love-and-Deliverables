using UnityEngine;
using TMPro;

[System.Serializable]
public class ClubResultUI
{
    [Tooltip("Key that matches GameStateManager.affectionScores, e.g. HUCP, HDAG, HUCG, CBE")]
    public string clubKey;

    [Tooltip("Pretty club name for the letter text")]
    public string displayName;

    [Header("Mail UI")]
    [Tooltip("Text component that will show the mail result (accept/reject).")]
    public TMP_Text mailText;

    [TextArea(3, 10)]
    public string acceptedTemplate =
        "Dear {PLAYER},\n\n" +
        "Congratulations! You have been accepted to {CLUB}.\n\n" +
        "Your performance during the process was impressive, and we are excited " +
        "to invite you to join our upcoming projects.";

    [TextArea(3, 10)]
    public string rejectedTemplate =
        "Dear {PLAYER},\n\n" +
        "Thank you for applying to {CLUB}.\n\n" +
        "After careful consideration, we are unable to offer you a position this cycle. " +
        "We encourage you to stay involved and consider applying again in the future.";
}

public class DecisionMakerCode : MonoBehaviour
{
    [Header("Admissions Settings")]
    [Tooltip("Points required for 100% acceptance. 100 pts → 100%.")]
    public int fullAcceptancePoints = 100;

    [Tooltip("Set up one entry for each consulting club.")]
    public ClubResultUI[] clubs;

    private bool decisionsMade = false;

    private void Start()
    {
        RunAdmissions();
    }

    public void RunAdmissions()
    {
        if (decisionsMade) return;
        decisionsMade = true;

        if (GameStateManager.instance == null)
        {
            Debug.LogError("DecisionMakerCode: GameStateManager.instance is null. Make sure GameStateManager is in the scene.");
            return;
        }

        string playerName = PlayerPrefs.GetString("PlayerName", "Applicant");

        foreach (var club in clubs)
        {
            if (string.IsNullOrEmpty(club.clubKey))
            {
                Debug.LogWarning("DecisionMakerCode: clubKey is empty for one of the entries.");
                continue;
            }

            // 1) Get points from your affection system
            int points = GameStateManager.instance.GetAffection(club.clubKey);
            float probability = Mathf.Clamp01(points / (float)fullAcceptancePoints);
            bool accepted = Random.value < probability;

            // 2) STORE THE RESULT so Score_Screen can read it later
            GameStateManager.instance.SetAdmissionResult(club.clubKey, accepted);

            // 3) Build the letter text as before
            string prettyName = string.IsNullOrEmpty(club.displayName) ? club.clubKey : club.displayName;
            float percent = probability * 100f;

            if (club.mailText != null)
            {
                string template = accepted ? club.acceptedTemplate : club.rejectedTemplate;
                string body = template
                    .Replace("{PLAYER}", playerName)
                    .Replace("{CLUB}", prettyName)
                    .Replace("{POINTS}", points.ToString())
                    .Replace("{CHANCE}", percent.ToString("0.##"));

                club.mailText.text = body;
            }

            Debug.Log(
                $"Admissions for {club.clubKey}: points={points}, chance={percent:0.##}%, accepted={accepted}");
        }
    }
}
