using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CharacterDisplayManager : MonoBehaviour
{
    public static CharacterDisplayManager instance;

    [Header("Components")]
    public Image characterImage;
    private RectTransform rectTransform;

    [Header("Settings")]
    public float slideDuration = 0.5f;

    private Vector2 onScreenPosition;
    private Vector2 offScreenPosition;
    private Coroutine currentAnimation;

    void Awake()
    {
        if (instance == null) instance = this;
        rectTransform = characterImage.GetComponent<RectTransform>();

        // Assume the position in the editor is the "On Screen" spot
        onScreenPosition = rectTransform.anchoredPosition;

        // Calculate off-screen offset relative to canvas size so it works at any resolution
        RectTransform canvasRect = GetComponentInParent<Canvas>().rootCanvas.GetComponent<RectTransform>();
        float canvasHalfWidth = canvasRect.rect.width / 2f;
        float characterHalfWidth = rectTransform.rect.width / 2f;
        // Push the character just past the right edge of the canvas
        float offScreenOffset = (canvasHalfWidth - onScreenPosition.x) + characterHalfWidth;
        offScreenPosition = new Vector2(onScreenPosition.x + offScreenOffset, onScreenPosition.y);

        // Start hidden
        rectTransform.anchoredPosition = offScreenPosition;
        characterImage.gameObject.SetActive(false);
    }

    public void UpdateCharacter(Sprite newSprite, bool triggerEntrance)
    {
        // CASE 1: No sprite provided -> Hide the character (Exit Stage Right)
        if (newSprite == null)
        {
            if (characterImage.gameObject.activeSelf)
                StartAnimation(offScreenPosition, false);
            return;
        }

        // CASE 2: New Character entering -> Slide In
        if (triggerEntrance)
        {
            characterImage.sprite = newSprite;
            characterImage.gameObject.SetActive(true);
            
            // Snap to off-screen first, then slide in
            rectTransform.anchoredPosition = offScreenPosition;
            StartAnimation(onScreenPosition, true);
        }
        // CASE 3: Emotion Change -> Instant Swap (No animation)
        else
        {
            characterImage.sprite = newSprite;
            // Ensure they are visible and in position
            characterImage.gameObject.SetActive(true);
            rectTransform.anchoredPosition = onScreenPosition; 
        }
    }

    private void StartAnimation(Vector2 targetPos, bool visibleAfter)
    {
        if (currentAnimation != null) StopCoroutine(currentAnimation);
        currentAnimation = StartCoroutine(SlideRoutine(targetPos, visibleAfter));
    }

    IEnumerator SlideRoutine(Vector2 target, bool visibleAfter)
    {
        Vector2 startPos = rectTransform.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slideDuration;
            // SmoothStep makes the movement start and stop gently
            t = t * t * (3f - 2f * t); 
            
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, target, t);
            yield return null;
        }

        rectTransform.anchoredPosition = target;
        characterImage.gameObject.SetActive(visibleAfter);
    }
}