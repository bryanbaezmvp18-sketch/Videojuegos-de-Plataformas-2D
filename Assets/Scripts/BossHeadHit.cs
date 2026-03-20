using UnityEngine;

public class BossHeadHit : MonoBehaviour
{
    public BossController bossController;
    public float bounceForce = 8f;
    public int damageToBoss = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (bossController != null)
            {
                bossController.TakeDamage(damageToBoss);
            }

            Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                playerRb.velocity = new Vector2(playerRb.velocity.x, bounceForce);
            }
        }
    }
}