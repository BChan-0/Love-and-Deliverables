using UnityEngine;
using TMPro;

/// <summary>
/// Controls the Score Screen UI. For each club, it checks whether the player
/// was accepted and turns on an "X" if so.
/// </summary>
public class ScoreScreenUI : MonoBehaviour
{
    [System.Serializable]
    public class ClubScoreUI
    {
        [Tooltip("Club key that matches GameStateManager (e.g. HUCP, HDAG, HUCG, CBE)")]
        public string clubKey;

        [Tooltip("Text label to show the club name on the score screen.")]
        public TMP_Text clubNameText;

        [Tooltip("GameObject (Image or Text) that shows an X. Will be set active if accepted.")]
        public GameObject acceptedX;
    }

    [Header("Clubs to display on the score screen")]
    public ClubScoreUI[] clubs;

    private void Start()
    {
        if (GameStateManager.instance == null)
        {
            Debug.LogError("ScoreScreenUI: GameStateManager.instance is null. Make sure it's in the scene from earlier.");
            return;
        }

        // For each club box, read the stored admission result and update the UI.
        foreach (var clubUI in clubs)
        {
            if (clubUI == null || string.IsNullOrEmpty(clubUI.clubKey))
                continue;

            // Set the label text if provided
            if (clubUI.clubNameText != null)
            {
                // You can change this to a nicer display name if you want
                clubUI.clubNameText.text = clubUI.clubKey;
            }

            // Check if this club accepted the player
            bool accepted = GameStateManager.instance.GetAdmissionResult(clubUI.clubKey);

            // Turn the X on if accepted, off if not
            if (clubUI.acceptedX != null)
            {
                clubUI.acceptedX.SetActive(accepted);
            }

            Debug.Log($"ScoreScreenUI: club {clubUI.clubKey} accepted={accepted}");
        }
    }
}
