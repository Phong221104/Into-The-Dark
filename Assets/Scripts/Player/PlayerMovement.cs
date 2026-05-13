using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 15f;

    private float move;
    bool isFacingRight = true;
    public bool isKnockingBack = false;
    public bool canMove;
    
    public bool isGround;
    public Transform groundCheck;
    public float groundCheckDistance = 0.05f;

    private float coyoteTime = 0.1f;
    private float jumpBufferTime = 0.17f;
    private float coyoteCounter;
    private float jumpBufferCounter;

    [HideInInspector] public bool dashPower;
    private bool canDash = true;
    private bool isDashing = false;
    private float dashDeathTime = 1.5f;
    private float dashForce = 15f;

    [HideInInspector] public bool climbPower;
    private float climb;
    [SerializeField] private bool isWall;
    [SerializeField] private float wallJumpForceX = 10f;
    [SerializeField] private float wallJumpTime = 0.2f;
    private bool isWallJumping;
    [SerializeField]private Transform wallCheck;
    [SerializeField] private float wallCheckDistance = 0.4f;

    [HideInInspector] public bool doubleJumpPower;
    private bool canDoubleJump;

    private Rigidbody2D rb;
    private Animator animator;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    public void Awake()
    {
        canMove = true;
        dashPower = false;
        climbPower = false;
        doubleJumpPower = false;
        
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public void Update()
    {
        GroundCheck();
        WallCheck();
        Movement();
        Climb();
        HandleJump();
        HandleFlip();
        HandleAnimation();
        HandleDash();
    }

    public void FixedUpdate()
    {
        HandleMovement();
    }

    public void HandleAnimation()
    {
        animator.SetFloat("YVelocity", rb.linearVelocityY);
        animator.SetBool("IsGround", isGround);
    }

    public void Movement()
    {
        move = Input.GetAxisRaw("Horizontal");
        animator.SetFloat("Speed", Mathf.Abs(move));    
    }

    public void HandleMovement()
    {
        if (isKnockingBack) return;

        if (isWall && climbPower && !isWallJumping)
        {
            rb.linearVelocity = new Vector2(
                move * speed,
                climb * speed
            );

            if (Input.GetButtonDown("Jump"))
            {
                StartCoroutine(WallJump());
            }

            return;
        }

        if (!canMove && isGround)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        if (isDashing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, 0);
            return;
        }

        rb.linearVelocity = new Vector2(
            move * speed,
            rb.linearVelocity.y
        );
    }


    public void GroundCheck()
    {
        isGround = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer) ? true : false;
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + groundCheckDistance * Vector3.down);
        Gizmos.DrawLine(wallCheck.position, wallCheck.position + wallCheckDistance * transform.right);
    }

    public void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0); // Trước khi nhảy reset vận tốc trục Y để tranh bị cộng dồn nhảy
        rb.AddForce(jumpForce * Vector2.up, ForceMode2D.Impulse);
    }

    public void HandleJump()
    {
        if (isGround)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (coyoteCounter > 0 && jumpBufferCounter > 0)
        {
            Jump();
            jumpBufferCounter = 0; //Nếu không reset, trong 1 vài frame sau vẫn thỏa mãn đồng thời 2 điều kiện, Jump() sẽ được gọi nhiều lần
            canDoubleJump = true;
        }
        else if(canDoubleJump && Input.GetButtonDown("Jump") && doubleJumpPower)
        {
            canDoubleJump = false;
            Jump();
        }
    }

    IEnumerator WallJump()
    {
        isWallJumping = true;

        float dir = -transform.localScale.x;

        rb.linearVelocity = new Vector2(
            dir * wallJumpForceX,
            jumpForce
        );

        yield return new WaitForSeconds(wallJumpTime);

        isWallJumping = false;
    }

    public void HandleDash()
    {
        if (!dashPower) return;
        if (dashPower)
        {
            if (canDash && !isDashing && Input.GetKeyDown(KeyCode.K))
            {
                StartCoroutine(Dash());
            }
        }
    }

    IEnumerator Dash()
    {
        isDashing = true;
        canDash = false;
        rb.AddForce(dashForce * transform.right, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.2f);
        isDashing = false;

        yield return new WaitForSeconds(dashDeathTime);

        canDash = true;
    }

    public void WallCheck()
    {
        isWall = Physics2D.Raycast(wallCheck.position, transform.right, wallCheckDistance, wallLayer) ? true : false; 
    }

    public void Climb()
    {
        climb = Input.GetAxisRaw("Vertical");
    }

    public void HandleFlip()
    {
        if (move < 0 && isFacingRight)
        {
            Flip();
        }
        else if (move > 0 && !isFacingRight)
        {
            Flip();
        }
    }

    public void Flip()
    {
        transform.Rotate(0, 180f, 0);
        isFacingRight = !isFacingRight;
    }

}
