using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Bindings — set per player in Inspector")]
    [SerializeField] private string moveLeftKey  = "a";         // Player A: "a"  / Player B: "leftArrow"
    [SerializeField] private string moveRightKey = "d";         // Player A: "d"  / Player B: "rightArrow"
    [SerializeField] private string jumpKey      = "space";     // Player A: "space" / Player B: "rightCtrl"

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private bool allowDoubleJump = false;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;         // Empty child GameObject at the feet
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.1f;

    private int jumpsRemaining;
    private bool isGrounded;
    private Rigidbody2D rb;
    private Key keyLeft, keyRight, keyJump;
    private JumpBoost jumpBoost;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpBoost = GetComponent<JumpBoost>();
        jumpsRemaining = 0;
        rb = GetComponent<Rigidbody2D>();
        jumpsRemaining = 0; // Force player to be grounded before first jump
        
        keyLeft  = (Key)System.Enum.Parse(typeof(Key), moveLeftKey,  true);
        keyRight = (Key)System.Enum.Parse(typeof(Key), moveRightKey, true);
        keyJump  = (Key)System.Enum.Parse(typeof(Key), jumpKey,      true);
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Ground check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Reset jumps on landing
        if (isGrounded)
            jumpsRemaining = allowDoubleJump ? 2 : 1;

        // Movement
        float moveX = 0f;
        if (keyboard[keyLeft].isPressed)  moveX = -1f;
        if (keyboard[keyRight].isPressed) moveX =  1f;

        rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y);

        // Jump
        if (keyboard[keyJump].wasPressedThisFrame && jumpsRemaining > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpsRemaining--;
        }

        float currentJumpForce = (jumpBoost != null && jumpBoost.isBoosted) 
            ? jumpForce * 1.8f  // boosted jump — tweak multiplier to taste
            : jumpForce;

        if (keyboard[keyJump].wasPressedThisFrame && jumpsRemaining > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, currentJumpForce);
            jumpsRemaining--;
        }
    }

}

