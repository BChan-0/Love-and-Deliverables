using UnityEngine;

public class BounceThreeTimes : MonoBehaviour
{
    public int maxBounces = 3;
    public float bounceDampen = 0.7f;   // reduces height after each bounce
    public float stopThreshold = 0.05f; // final stop velocity

    private int bounceCount = 0;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Only count bounces when hitting something below the object
        if (collision.contacts[0].normal.y > 0.5f)
        {
            bounceCount++;

            if (bounceCount <= maxBounces)
            {
                // Dampen vertical bounce
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    rb.linearVelocity.y * bounceDampen
                );
            }
            else
            {
                // After the final bounce, stop movement completely
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }
        }
    }
}