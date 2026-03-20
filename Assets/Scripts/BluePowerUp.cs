using UnityEngine;

public class BluePowerUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerBlueShoot playerShoot = other.GetComponent<PlayerBlueShoot>();

            if (playerShoot != null)
            {
                playerShoot.hasBluePower = true;
            }

            Destroy(gameObject);
        }
    }
}