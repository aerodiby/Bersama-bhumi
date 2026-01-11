using System;
using UnityEngine;

public class WallSlide : MonoBehaviour
{
    private float groundCheckRadius = 0.2f;
    private float Horizontal;
    private bool isWallSliding;
    private float wallSlidingSpeed = 2.5f;
    private bool isWallJumping;
    private float wallJumpingDuration = 0.4f;
    private Vector2 wallJumpingPower = new Vector2(8f, 16f);



    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform wallCheckRight;
    [SerializeField] private Transform wallCheckLeft;
    [SerializeField] private LayerMask wallLayer;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Horizontal = Input.GetAxisRaw("Horizontal");
    }

    void Update()
    {
        WallSliding();
        WallJump();
    }

    void FixedUpdate()
    {
        if (isWallJumping)
        {
            float moveInput = Input.GetAxisRaw("Horizontal");
            rb.linearVelocity = new Vector2(moveInput * -9f, rb.linearVelocity.y);
        }

    }


    private bool IsWalledRight()
    {

        return Physics2D.OverlapCircle(wallCheckRight.position, 0.2f, wallLayer);
    }
    private bool IsWalledLeft()
    {


        return Physics2D.OverlapCircle(wallCheckLeft.position, 0.2f, wallLayer);

    }
    private bool IsWalled()
    {
        return IsWalledRight() || IsWalledLeft();
    }
    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void WallSliding()
    {
        if (IsWalled() && !IsGrounded())
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -wallSlidingSpeed, float.MaxValue));
        }

        else
        {
            isWallSliding = false;
        }
    }

    private void WallJump()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput != 0 && Input.GetKeyDown(KeyCode.W) && isWallSliding)
        {
            if (IsWalledRight())
            {
                isWallJumping = true;
                rb.linearVelocity = new Vector2(-wallJumpingPower.x, wallJumpingPower.y);

            }
            else if (IsWalledLeft())
            {
                isWallJumping = true;
                rb.linearVelocity = new Vector2(wallJumpingPower.x, wallJumpingPower.y);
            }
            else
            {
                isWallJumping = false;
            }

            Invoke(nameof(StopWallJumping), wallJumpingDuration);
        }
    }
    private void StopWallJumping()
    {
        isWallJumping = false;
    }


}
