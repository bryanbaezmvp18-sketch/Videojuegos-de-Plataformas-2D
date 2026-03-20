using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;
    public float jumpForce = 7f;
    public float obstacleCheckDistance = 0.6f;
    public float groundCheckDistance = 0.7f;

    private Rigidbody2D rb;
    private int direccionMovimiento = 1;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Mover();
        RevisarSuelo();
        RevisarObstaculo();
        GirarSprite();
    }

    void Mover()
    {
        rb.velocity = new Vector2(speed * direccionMovimiento, rb.velocity.y);
    }

    void RevisarSuelo()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance);

        if (hit.collider != null && hit.collider.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    void RevisarObstaculo()
    {
        Vector2 direccion = direccionMovimiento == 1 ? Vector2.right : Vector2.left;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direccion, obstacleCheckDistance);

        if (hit.collider != null && hit.collider.CompareTag("Ground") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    void GirarSprite()
    {
        if (direccionMovimiento > 0)
        {
            transform.localScale = new Vector3(5, 5, 5);
        }
        else
        {
            transform.localScale = new Vector3(-5, 5, 5);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (PlayerLifeSystem.instance != null)
            {
                PlayerLifeSystem.instance.LoseLife("Golpeado por enemigo terrestre");
            }
        }

        if (collision.gameObject.name == "LimiteIzquierdo" || collision.gameObject.name == "Limitederecho")
        {
            direccionMovimiento *= -1;
        }
    }
}