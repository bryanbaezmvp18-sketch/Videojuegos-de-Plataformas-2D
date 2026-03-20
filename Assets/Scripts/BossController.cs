using UnityEngine;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
    [Header("Vida del Boss")]
    public int maxLives = 10;
    public int bossLives = 10;

    [Header("Barra de vida")]
    public Slider healthSlider;
    public Image fillImage;

    [Header("Velocidad por fase")]
    public float speedFase1 = 2f;
    public float speedFase2 = 3.5f;
    public float speedFase3 = 5f;

    [Header("Disparo")]
    public GameObject fireballPrefab;
    public Transform firePoint;
    public float shootIntervalFase1 = 3f;
    public float shootIntervalFase2 = 2f;
    public float shootIntervalFase3 = 1f;
    public float firePointOffsetX = 0.6f;

    [Header("Embestida")]
    public float dashSpeed = 10f;
    public float dashDuration = 0.8f;
    public float dashCooldown = 4f;

    private SpriteRenderer sr;
    private Rigidbody2D rb;

    private int currentFase = 1;
    private int direction = 1;
    private bool isDead = false;
    private float shootTimer;

    private float dashTimer = 0f;
    private float dashCooldownTimer = 0f;
    private bool isDashing = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        bossLives = maxLives;
        shootTimer = shootIntervalFase1;
        dashCooldownTimer = dashCooldown;

        UpdateFase();
        UpdateHealthBar();

        if (sr != null)
            sr.flipX = false;
    }

    void Update()
    {
        if (isDead) return;

        UpdateFase();
        HandleMovement();
        HandleShooting();
    }

    void HandleMovement()
    {
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;

            Vector3 posDash = transform.position;
            posDash.x += direction * dashSpeed * Time.deltaTime;
            transform.position = posDash;

            if (dashTimer <= 0f)
            {
                isDashing = false;
                dashCooldownTimer = dashCooldown;
            }

            return;
        }

        dashCooldownTimer -= Time.deltaTime;

        if (dashCooldownTimer <= 0f)
        {
            isDashing = true;
            dashTimer = dashDuration;
            return;
        }

        float currentSpeed = GetCurrentSpeed();

        Vector3 pos = transform.position;
        pos.x += direction * currentSpeed * Time.deltaTime;
        transform.position = pos;
    }

    void HandleShooting()
    {
        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0f)
        {
            ShootFireball();
            shootTimer = GetCurrentShootInterval();
        }
    }

    void ShootFireball()
    {
        if (fireballPrefab == null || firePoint == null) return;

        Vector3 spawnPosition = firePoint.position;
        spawnPosition.x = transform.position.x + (firePointOffsetX * direction);
        spawnPosition.y = firePoint.position.y;

        GameObject newFireball = Instantiate(fireballPrefab, spawnPosition, Quaternion.identity);

        FireballBoss fireballScript = newFireball.GetComponent<FireballBoss>();
        if (fireballScript != null)
        {
            fireballScript.SetDirection(direction);
        }
    }

    float GetCurrentSpeed()
    {
        if (currentFase == 1) return speedFase1;
        if (currentFase == 2) return speedFase2;
        return speedFase3;
    }

    float GetCurrentShootInterval()
    {
        if (currentFase == 1) return shootIntervalFase1;
        if (currentFase == 2) return shootIntervalFase2;
        return shootIntervalFase3;
    }

    void UpdateFase()
    {
        float porcentajeVida = (float)bossLives / maxLives;

        if (porcentajeVida > 0.66f)
            currentFase = 1;
        else if (porcentajeVida > 0.33f)
            currentFase = 2;
        else
            currentFase = 3;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        bossLives -= damage;

        if (bossLives < 0)
            bossLives = 0;

        Debug.Log("Vida del Boss: " + bossLives);

        UpdateFase();
        UpdateHealthBar();

        if (bossLives <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxLives;
            healthSlider.value = bossLives;
        }

        if (fillImage != null)
        {
            float porcentajeVida = (float)bossLives / maxLives;
            Color colorActual = Color.Lerp(Color.red, Color.green, porcentajeVida);
            fillImage.color = colorActual;
        }
    }

    void Die()
    {
        isDead = true;

        if (rb != null)
            rb.velocity = Vector2.zero;

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("BossLeftLimit"))
        {
            direction = 1;
            if (sr != null) sr.flipX = false;
        }
        else if (other.CompareTag("BossRightLimit"))
        {
            direction = -1;
            if (sr != null) sr.flipX = true;
        }
    }
}