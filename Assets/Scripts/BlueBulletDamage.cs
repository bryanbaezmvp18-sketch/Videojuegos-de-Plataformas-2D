using UnityEngine;

public class BlueBulletDamage : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        BossController boss = other.GetComponent<BossController>();

        if (boss == null)
        {
            boss = other.GetComponentInParent<BossController>();
        }

        if (boss != null)
        {
            boss.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}