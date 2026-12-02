using System;
using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class CADE_PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private CADE_ItemManager itemManager;

    [SerializeField]
    private Rigidbody2D rb;

    [Header("Movement")]
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private float sprintSpeed = 10f;

    [Header("Jumping")]
    [SerializeField]
    private float jumpHeight = 10f;
    [SerializeField] //added in a way so we can give player as many jumps as we want
    private int extraJumps = 1; //I think we can link this to an item to give them the jump but im not exactly sure. 
    [SerializeField] private float jumpBuffer = 0.1f;
    private int extraJumpsRemaining = 0;
    private int wallJumpsRemaining;
    private int wallJumpsMax = 5;
    private float jumpBufferCounter = 0f;

    [Header("Dashing")]
    [SerializeField]
    private float dashForce = 100;
    [SerializeField]
    private float dashCooldown = 0.5f;

    [Header("Ground Check")]
    [SerializeField]
    private Vector2 boxSize;
    [SerializeField]
    private float castDistance;
    [SerializeField]
    private LayerMask groundLayer;
    [SerializeField] private float coyoteTime = 0.1f;
    private float coyoteTimeCounter = 0f;

    [Header("Wall Check")]
    [SerializeField] private float wallCheckDistance = 0.6f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float wallSlideSpeed = 2f;
    [SerializeField] private float wallJumpForceX = 8f;
    [SerializeField] private float wallJumpForceY = 10f;
    [SerializeField] private float wallJumpLockTime = 0.15f;
    [SerializeField] private GameEvent OnLose;
    private Vector3 PlayerSpawnPosition;
    private bool isTouchingWallRight;
    private bool isTouchingWallLeft;
    private bool isWallSliding;
    private float wallJumpLockCounter;




    [Header("Gravity")]
    [SerializeField]
    private float baseGravity = 1;
    [SerializeField]
    private float moonGravityScale = 0.6f;
    [SerializeField]
    private float maxFallSpeed = 18;
    [SerializeField]
    private float fallSpeedMultipler = 2f;


    [Header("Animation")]
    [SerializeField]
    private SpriteRenderer sprite;
    [SerializeField]
    private Animator animator;

    [Header("Audio")] 
    [SerializeField] private AudioClip walking;
    [SerializeField] private AudioClip jumping;
    [SerializeField] private AudioClip dashing;
    private AudioSource auds;

    private bool jumpReleased;
    private float horizontalMovement;
    private float finalSpeed;
    private float verticalMovement;
    private float nextDashTime = 0f;
    private bool isDashing;
    private bool isSticky = false;
    private bool isInvSticky = false;
    private bool isTouchingNorm = false;
    private bool isFacingLeft = false;

    public UnityEvent<int> OnMoonGravityRuleDiscovery = new UnityEvent<int>();
    private bool hasMoonGravity = false;

    public UnityEvent<int> OnPlayerSmallRuleDiscovery = new UnityEvent<int>();

    public UnityEvent<int> LimitedWallJumpRuleDiscovery = new UnityEvent<int>();

    public UnityEvent<int> LeftRightInvertedDiscovery = new UnityEvent<int>();

    // Variables for random rules
    private bool invertXMov = false;

    [SerializeField] private float maxDashTime = 2f;
    private float dashTimer;

    private void Start()
    {
        auds = GetComponent<AudioSource>();
        PlayerSpawnPosition = gameObject.transform.position;

        finalSpeed = moveSpeed;
    }

    private void Update() {
        if (isGrounded()) {
            coyoteTimeCounter = coyoteTime;
            extraJumpsRemaining = extraJumps;
            wallJumpsRemaining = wallJumpsMax;
        } else {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0f) {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0f && isGrounded() && !itemManager.inv_DoubleJumpFlag) {
            PerformJump();
            jumpBufferCounter = 0f;
        }

        isTouchingWallLeft = checkWall(Vector2.left);
        isTouchingWallRight = checkWall(Vector2.right);

        if (isTouchingWallLeft || isTouchingWallRight)
        {
            if (itemManager.inv_wallJumpFlag)
            {
                OnLose.Raise();
            }
        }

        bool pressingOnWall = (isTouchingWallRight && horizontalMovement > 0f) || (isTouchingWallLeft && horizontalMovement < 0f);

        if (pressingOnWall && isTouchingWallLeft)
        {
            animator.SetBool("pressingWall", true);
            sprite.flipX = false;
        }
        else if (pressingOnWall && isTouchingWallRight)
        {
            animator.SetBool("pressingWall", true);
            sprite.flipX = true;
        }
        else
        {
            animator.SetBool("pressingWall", false);
            sprite.flipX = isFacingLeft;
        }

        isWallSliding = !isGrounded() && pressingOnWall && rb.linearVelocityY < 0f;

        animator.SetBool("inAir", !isGrounded());

        if (wallJumpLockCounter > 0f) {
            wallJumpLockCounter -= Time.deltaTime;
        }

        //can take this out if we don't want jump refresh on wall jumps
        if (isWallSliding) {
            extraJumpsRemaining = extraJumps;
        }
    }

    void FixedUpdate() {
        if (isDashing) return;

        if ((wallJumpLockCounter <= 0f && !isInvSticky) || (wallJumpLockCounter <= 0f && isTouchingNorm)) {
            rb.linearVelocity = new Vector2(horizontalMovement * finalSpeed, rb.linearVelocityY);
        }

        if (isWallSliding)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocityY, -wallSlideSpeed));
        }
        else if (!isSticky && !isDashing)
        {
            Gravity();
        }

        if (isSticky)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, verticalMovement * finalSpeed);
        if (isInvSticky && !isTouchingNorm)
            rb.constraints |= RigidbodyConstraints2D.FreezePositionX;
        else
            rb.constraints &= ~RigidbodyConstraints2D.FreezePositionX;

        sprite.flipX = isFacingLeft;

    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
        verticalMovement = context.ReadValue<Vector2>().y;

        if (context.performed) {
            auds.generator = walking;
            if (isGrounded()) {
                auds.loop = true;
                auds.Play();
            } else {
                auds.Stop();
            }
            if (horizontalMovement != 0)
            {
                animator.SetBool("isRunning", true);
            }

        }
        else if (context.canceled)
        {
            auds.loop = false;
            auds.Stop();
            animator.SetBool("isRunning", false);
        }

        if (invertXMov) {
            Debug.Log("Inverting movement");
            LeftRightInvertedDiscovery.Invoke((int)CADE_RandomRulesList.DashRules.LeftRightInverted);
            horizontalMovement *= -1f;
            verticalMovement *= -1f;
        }

        if (horizontalMovement < 0)
        {
            isFacingLeft = true;
        }
        else if (horizontalMovement > 0)
        {
            isFacingLeft = false;
        }

    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed) {
            if (!isGrounded() && extraJumpsRemaining <= 0 && !isWallSliding)
                jumpBufferCounter = jumpBuffer;
            else
                PerformJump();
        } else if (context.canceled) {
            auds.Stop();
            CADE_Jump.Cut_Jump(rb, ref jumpReleased);
        }

        if (hasMoonGravity)
        {
            OnMoonGravityRuleDiscovery.Invoke((int)CADE_RandomRulesList.DoubleJumpRules.LowGravity);
        }
    }

    public void PerformJump() {
        auds.PlayOneShot(jumping);
        if (coyoteTimeCounter <= 0f && extraJumpsRemaining <= 0 && !isWallSliding) return;
        if (itemManager.doubleJumpFlag)
        {
            CADE_Jump.Double_Jump(rb, jumpHeight, ref coyoteTimeCounter, ref jumpReleased, ref extraJumpsRemaining);
        }
        else if (itemManager.wallJumpFlag)
        {
            CADE_Jump.Wall_Jump(rb, jumpHeight, ref coyoteTimeCounter, ref jumpReleased,
                ref extraJumpsRemaining, ref wallJumpsRemaining, wallJumpsMax, ref extraJumps, ref wallJumpLockCounter, ref wallJumpLockTime,
                wallJumpForceX, wallJumpForceY, isWallSliding, isTouchingWallLeft, isTouchingWallRight, OnLose, LimitedWallJumpRuleDiscovery);
        }
        else if (!isSticky && !isInvSticky && !itemManager.inv_DoubleJumpFlag)
        {
            CADE_Jump.Jump(rb, jumpHeight, ref coyoteTimeCounter, ref jumpReleased);
        }
    }

    public void Dash(InputAction.CallbackContext context) {
        if (itemManager.dashFlag || itemManager.inv_DashFlag)
        {
            if (context.performed && Time.time >= nextDashTime)
            {
                auds.PlayOneShot(dashing);
                animator.SetBool("isDashing", true);
                nextDashTime = Time.time + dashCooldown;
                if (itemManager.dashFlag)
                    StartCoroutine(PerformDash(horizontalMovement));
                else
                    StartCoroutine(PerformDash(-1));
            }
        }
    }

    private IEnumerator PerformDash(float dir) {
        isDashing = true;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        if (!isFacingLeft && itemManager.dashFlag) {
            rb.AddForce(transform.right * dashForce, ForceMode2D.Impulse);
        } else {
            if (itemManager.dashFlag)
                rb.AddForce(-transform.right * dashForce, ForceMode2D.Impulse);
            else {
                rb.gravityScale = 0f;
                rb.AddForce(-transform.up * dashForce, ForceMode2D.Impulse);
            }
        }

        yield return new WaitForSeconds(0.1f);

        animator.SetBool("isDashing", false);

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -baseGravity * fallSpeedMultipler);
        Gravity();
        isDashing = false;
    }

    private void Gravity()
    {
        if (rb.linearVelocityY < 0)
        {
            rb.gravityScale = baseGravity * fallSpeedMultipler;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocityY, -maxFallSpeed));
        }
        else {
            rb.gravityScale = baseGravity;
        }
    }

    private bool isGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, castDistance, groundLayer);
        if (hit) {
            return true;
        } else {
            return false;
        }
    }

    private bool checkWall(Vector2 dir) {
        RaycastHit2D hitWall = Physics2D.Raycast(transform.position, dir, wallCheckDistance, wallLayer);
        Debug.DrawRay(transform.position, dir * wallCheckDistance, hitWall ? Color.green : Color.red);
        //if (hitWall)
        //    Debug.Log($"Wall hit: {hitWall.collider.name} on layer {LayerMask.LayerToName(hitWall.collider.gameObject.layer)}");
        return hitWall;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance, boxSize);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * wallCheckDistance);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.left * wallCheckDistance);
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("StickyTile") && (itemManager.stickyFlag || itemManager.inv_StickyFlag)) {
            isSticky = true;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
            if (itemManager.inv_StickyFlag) {
                isInvSticky = true;
            }
        }
        if (other.gameObject.CompareTag("NormalTile"))
            isTouchingNorm = true;
    }
    private void OnCollisionStay2D(Collision2D other) {
        if (other.gameObject.CompareTag("StickyTile") && (itemManager.stickyFlag || itemManager.inv_StickyFlag))
            rb.gravityScale = 0f;
    }

    private void OnCollisionExit2D(Collision2D other) {
        if (other.gameObject.CompareTag("StickyTile") && (itemManager.stickyFlag || itemManager.inv_StickyFlag)) {
            isSticky = false;
            Gravity();
            if (itemManager.inv_StickyFlag)
                isInvSticky = false;
        }
        if (other.gameObject.CompareTag("NormalTile"))
            isTouchingNorm = false;
    }
    public void SmartyPants()
    {
        StartCoroutine(RuleAnimation());
    }

    IEnumerator RuleAnimation()
    {
        //buffer in case player died or someth
        yield return new WaitForSeconds(1.5f);

        animator.SetBool("rememberedRule", true);
        yield return new WaitForSeconds(1);
        animator.SetBool("rememberedRule", false);
    }

    public void MoonGravity()
    {
        baseGravity = moonGravityScale;
        hasMoonGravity = true;
    }

    public void BabyMode()
    {
        transform.localScale = new Vector2(0.5f, 0.5f);

        OnPlayerSmallRuleDiscovery.Invoke((int)CADE_RandomRulesList.WallJumpRules.TinyPlayer);
    }
    
    // random rules
    public void invertXMovement() {
        Debug.Log("Set x movement inversion");
        invertXMov = true;
    }

}
