using UnityEngine;
using UnityEngine.SceneManagement;

public class FireballBoss : MonoBehaviour
{
    public float speed = 6f;
    private int direction = 1;

    public void SetDirection(int dir)
    {
        direction = dir;
    }

    void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        // Ignorar al boss
        if (other.CompareTag("Boss"))
        {
            return;
        }

        // Ignorar límites del boss
        if (other.CompareTag("BossLeftLimit") || other.CompareTag("BossRightLimit"))
        {
            return;
        }

        // Ignorar diamantes/gemas por nombre
        if (other.gameObject.name.Contains("gem"))
        {
            return;
        }

        Destroy(gameObject);
    }
}