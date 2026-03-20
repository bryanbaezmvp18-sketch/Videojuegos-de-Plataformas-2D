using UnityEngine;

public class PlayerBlueShoot : MonoBehaviour
{
    [Header("Power")]
    public bool hasBluePower = false;

    [Header("Disparo")]
    public GameObject blueBulletPrefab;
    public Transform firePoint;
    public float shootSpeed = 8f;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!hasBluePower) return;

        if (Input.GetKeyDown(KeyCode.X))
        {
            Shoot();
        }
    }

    void Shoot()
{
    if (blueBulletPrefab == null || firePoint == null) return;

    int direction = 1;

    // Detectar dirección real del player
    if (transform.localScale.x < 0)
        direction = -1;

    Vector3 spawnPos = firePoint.position;
    spawnPos.x += 0.5f * direction;

    GameObject bullet = Instantiate(blueBulletPrefab, spawnPos, Quaternion.identity);

    Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

    if (rb != null)
    {
        rb.velocity = new Vector2(direction * shootSpeed, 0f);
    }
}
}
