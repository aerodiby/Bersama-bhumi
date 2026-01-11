using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class LadderMovement : MonoBehaviour
{

    private float vertical;
    private float climbingSpeed = 2f;
    private bool isClimbing;
    private bool isLadder;

    [SerializeField] private Rigidbody2D rb;
    void Update()
    {
        vertical = Input.GetAxis("Vertical");

        if (isLadder && Input.GetKeyDown(KeyCode.LeftShift))
        {
            isClimbing = true;
        }
    }

    void FixedUpdate()
    {
        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, vertical * climbingSpeed);
        }
        else
        {
            rb.gravityScale = 3f;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isLadder = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isLadder = false;
            isClimbing = false;
        }
    }
}
