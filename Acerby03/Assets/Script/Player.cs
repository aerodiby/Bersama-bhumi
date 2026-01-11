using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class Player : MonoBehaviour
{

    private float groundCheckRadius = 0.2f;
    private float speed = 6f;
    private float jumpForce = 12f;
    private int extraJumpValue = 1;
    public int health = 10;
    private int maxHealth = 10;
    private int extraJump;
    private bool isGrounded;

    private SpriteRenderer spriteRenderer;


    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        }

        if (isGrounded)
        {
            extraJump = extraJumpValue;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.y, jumpForce);
            }
            // Nyalain kalo mau pake double jump (TapInteraction masih eror)
            // else if (extraJump > 0)
            // {
            //     rb.linearVelocity = new Vector2(rb.linearVelocity.y, jumpForce);
            //     extraJump--;
            // }
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Damage1"))
        {
            health -= 1;
            if (health <= 0)
            {
                Die();
            }
        }
        else if (collision.gameObject.CompareTag("Damage2"))
        {
            health -= 2;
            if (health <= 0)
            {
                Die();
            }
        }
        else if (collision.gameObject.CompareTag("Damage3"))
        {
            health -= 3;
            if (health <= 0)
            {
                Die();
            }
        }
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        health = maxHealth / 2;
    }
}
