using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float velocity = 5f;
    [SerializeField] private float jumpForce = 10f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Damage")]
    [SerializeField] private float damageCooldown = 1f;

    private int currentHealth;
    private Rigidbody2D rb;
    private float horizontalMovement;
    private bool isGrounded;

    private bool touchingSpike;
    private float damageTimer;

    private Animator animation;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animation = GetComponent<Animator>();

        currentHealth = maxHealth;
    }

    void Update()
    {
        // Horizontal input
        horizontalMovement = Input.GetAxisRaw("Horizontal");

        // Walking animation
        if (horizontalMovement != 0)
        {
            animation.SetBool("IsWalking", true);
            FlipCharacter();    
        }else
        {
            animation.SetBool("IsWalking", false);
        }

        // Jump
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            animation.SetTrigger("IsJumping");

            isGrounded = false;
        }

        // Damage over time
        if (touchingSpike)
        {
            damageTimer -= Time.deltaTime;

            if (damageTimer <= 0f)
            {
                TakeDamage(1);
                damageTimer = damageCooldown;
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalMovement * velocity, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Ground check
        if (collision.gameObject.CompareTag("Floor"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // Left ground
        if (collision.gameObject.CompareTag("Floor"))
        {
            isGrounded = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Spike damage
        if (collision.CompareTag("Spike"))
        {
            touchingSpike = true;

            TakeDamage(1);

            damageTimer = damageCooldown;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        // Stop spike damage
        if (collision.CompareTag("Spike"))
        {
            touchingSpike = false;
        }
    }

    void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        // Emit damage event
        GameEvents.OnPlayerDamaged?.Invoke(currentHealth);

        // Death check
        if (currentHealth == 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Emit game over event
        GameEvents.OnGameOver?.Invoke();

        Destroy(gameObject);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    void FlipCharacter()
    {
        if (horizontalMovement > 0f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (horizontalMovement < 0f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }
}