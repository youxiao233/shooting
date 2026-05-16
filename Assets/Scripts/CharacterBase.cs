using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    [Header("Movement")]//基础信息
    [SerializeField] protected float moveSpeed = 7f;
    [SerializeField] protected float jumpForce = 12f;

    [Header("Ground Check")]
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckRadius = 0.12f;
    [SerializeField] protected LayerMask groundLayer;
    protected Rigidbody2D rb;

    protected Vector3 initialScale; //初始化
    protected float horizontalInput;
    protected bool jumpRequested;
    protected bool isGrounded;
    protected bool facingRight = true;

    public bool IsGrounded => isGrounded;
    public bool FacingRight => facingRight;



    protected void Awake()//实例化时自动调用
    {
        rb = GetComponent<Rigidbody2D>();//取RB组件的信息
        rb.freezeRotation = true;//锁定旋转
        initialScale = transform.localScale;//初始化缩放
        facingRight = initialScale.x >= 0f;//朝向
    }
    protected void FixedUpdate()
    {
        CheckGrounded();
        Move();
        HandleJump();
        UpdateFacing();
    }

    // Start is called before the first frame update
    protected void Move()
    {
        rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);
    }

    protected void HandleJump()
    {
        if (jumpRequested && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        jumpRequested = false;
    }

    protected void CheckGrounded()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    protected void UpdateFacing()
    {
        if (horizontalInput > 0f && !facingRight)
        {
            Flip();
        }
        else if (horizontalInput < 0f && facingRight)
        {
            Flip();
        }
    }

    protected void Flip()
    {
        facingRight = !facingRight;
        float direction = facingRight ? 1f : -1f;
        transform.localScale = new Vector3(Mathf.Abs(initialScale.x) * direction, initialScale.y, initialScale.z);
    }

    protected void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
