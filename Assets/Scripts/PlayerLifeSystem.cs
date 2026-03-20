using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PlayerLifeSystem : MonoBehaviour
{
    public static PlayerLifeSystem instance;

    [Header("Vidas")]
    public int maxLives = 3;
    public int currentLives = 3;

    [Header("Referencia del Player")]
    public Transform player;
    private Vector3 spawnPoint;

    [Header("UI")]
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI messageText;

    [Header("Tiempo de espera al perder vida")]
    public float respawnDelay = 1f;

    private bool isProcessingDeath = false;
    private LevelTimer levelTimer;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (player != null)
        {
            spawnPoint = player.position;
        }

        currentLives = maxLives;
        UpdateLivesUI();

        levelTimer = FindObjectOfType<LevelTimer>();

        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    public void LoseLife(string deathReason)
    {
        if (isProcessingDeath) return;
        StartCoroutine(LoseLifeCoroutine(deathReason));
    }

    IEnumerator LoseLifeCoroutine(string deathReason)
    {
        isProcessingDeath = true;

        currentLives--;
        UpdateLivesUI();

        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = "Perdiste una vida\nCausa: " + deathReason;
        }

        if (player != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.simulated = false;
            }
        }

        yield return new WaitForSeconds(respawnDelay);

        if (currentLives > 0)
        {
            if (player != null)
            {
                player.position = spawnPoint;

                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.simulated = true;
                }
            }

            if (levelTimer != null)
            {
                levelTimer.ResetTimer();
            }

            if (messageText != null)
            {
                messageText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (messageText != null)
            {
                messageText.gameObject.SetActive(true);
                messageText.text = "GAME OVER\nCausa: " + deathReason;
            }

            yield return new WaitForSeconds(2f);

            string escenaActual = SceneManager.GetActiveScene().name;

            if (escenaActual == "Nivel 2" || escenaActual == "Nivel 3")
            {
                SceneManager.LoadScene("Nivel 1");
            }
            else
            {
                SceneManager.LoadScene(escenaActual);
            }
        }

        isProcessingDeath = false;
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "Vidas: " + currentLives;
        }
    }
}