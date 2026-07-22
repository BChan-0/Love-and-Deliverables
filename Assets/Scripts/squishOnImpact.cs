using UnityEngine;

public class SquishBounce2D : MonoBehaviour
{
    public float impactSquish = 0.3f;   // how much it squashes
    public float returnSpeed = 10f;     // how fast it goes back to normal
    public float velocityThreshold = 2f; // how hard it must hit to squish

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Squish only on real impacts
        if (collision.relativeVelocity.magnitude > velocityThreshold)
        {
            Vector2 normal = collision.contacts[0].normal;

            // If landing on ground (normal points up)
            if (normal.y > 0.5f)
            {
                // Squash vertically, stretch horizontally
                transform.localScale = new Vector3(
                    originalScale.x + impactSquish,
                    originalScale.y - impactSquish,
                    1f
                );
            }
        }
    }

    void Update()
    {
        // Smoothly return to original size
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            originalScale,
            Time.deltaTime * returnSpeed
        );
    }
}