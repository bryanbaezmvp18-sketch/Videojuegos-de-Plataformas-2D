using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Tiempo del nivel")]
    public float startTime = 60f;
    private float currentTime;

    [Header("UI")]
    public TextMeshProUGUI timerText;

    private bool timeRunning = true;

    void Start()
    {
        currentTime = startTime;
        UpdateTimerUI();
    }

    void Update()
    {
        if (!timeRunning) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            timeRunning = false;
            UpdateTimerUI();

            if (PlayerLifeSystem.instance != null)
            {
                PlayerLifeSystem.instance.LoseLife("Tiempo agotado");
            }
            return;
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = "Tiempo: " + Mathf.CeilToInt(currentTime);
        }
    }

    public void ResetTimer()
    {
        currentTime = startTime;
        timeRunning = true;
        UpdateTimerUI();
    }
}