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

    private bool facingRight = true;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        if (moveInput > 0 && !facingRight)      //jika player bergerak ke kanan dan saat ini sedang menghadap kiri maka balikkan arah
            Flip();                             //maka balikkan arah
        else if (moveInput < 0 && facingRight)  //jika player bergerak ke kiri dan saat ini sedang menghadap kanan
            Flip();                             //maka balikkan arah

        if (isGrounded)
        {
            extraJump = extraJumpValue;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }
    }

    void Flip()
    {
        facingRight = !facingRight;

        transform.Rotate(0f, 180f, 0f);         //flip player secara dengan memutar 180 derajat pada sumbu Y, supaya firepointnya ikut pindah dan menghadap kiri
    }                                           //ada bug di view game karena kamera masih jadi child dari player, pisah dulu kameranya baru work secara view game

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Damage1"))
            TakeDamage(1);
        else if (collision.gameObject.CompareTag("Damage2"))
            TakeDamage(2);
        else if (collision.gameObject.CompareTag("Damage3"))
            TakeDamage(3);
    }

    void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0)
            Die();
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        health = maxHealth / 2;
    }
}
