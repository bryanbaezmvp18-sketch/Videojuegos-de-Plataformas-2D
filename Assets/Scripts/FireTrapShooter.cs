using UnityEngine;

public class FireTrapShooter : MonoBehaviour
{
    [Header("Proyectil")]
    public GameObject fireballPrefab;
    public Transform firePointRight;
    public Transform firePointLeft;

    [Header("Disparo")]
    public float shootInterval = 2f;

    private float timer;

    void Start()
    {
        timer = shootInterval;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ShootBothSides();
            timer = shootInterval;
        }
    }

    void ShootBothSides()
    {
        if (fireballPrefab == null) return;

        // Disparo hacia la derecha
        if (firePointRight != null)
        {
            GameObject fireballRight = Instantiate(fireballPrefab, firePointRight.position, Quaternion.identity);

            FireballBoss fireballScriptRight = fireballRight.GetComponent<FireballBoss>();
            if (fireballScriptRight != null)
            {
                fireballScriptRight.SetDirection(1);
            }
        }

        // Disparo hacia la izquierda
        if (firePointLeft != null)
        {
            GameObject fireballLeft = Instantiate(fireballPrefab, firePointLeft.position, Quaternion.identity);

            FireballBoss fireballScriptLeft = fireballLeft.GetComponent<FireballBoss>();
            if (fireballScriptLeft != null)
            {
                fireballScriptLeft.SetDirection(-1);
            }
        }
    }
}