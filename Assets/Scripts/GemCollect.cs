using UnityEngine;

public class GemCollect : MonoBehaviour
{
    private bool collected = false;
    public AudioClip collectSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            collected = true;

            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }

            GameManager.instance.CollectGem();
            Destroy(gameObject);
        }
    }
}