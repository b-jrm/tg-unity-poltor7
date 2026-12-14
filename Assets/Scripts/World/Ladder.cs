
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Ladder : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private PlayerController2D playerController;

    [Header("Ladder")]
    public float climbSpeed = 3f;
    public float exitHop = 3f;
    public float normalGravity = 3.5f;

    [HideInInspector]
    public bool onLadder = false;

    private float verticalInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController2D>();
    }

    void Update()
    {
        var kb = Keyboard.current;

        if (kb == null)
        {
            verticalInput = 0f;
            return;
        }

        verticalInput = 0f;

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)
            verticalInput = 1f;

        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)
            verticalInput = -1f;
    }

    void FixedUpdate()
    {
        if (!onLadder)
            return;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            verticalInput * climbSpeed
        );
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Ladder"))
            return;

        if (!onLadder && Mathf.Abs(verticalInput) > 0)
        {
            onLadder = true;
            rb.gravityScale = 0f;

            if (playerController != null)
            {
                playerController.usingLadder = true;
                playerController.IsJumping = false;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Ladder"))
            return;

        bool wasClimbing = onLadder;

        onLadder = false;
        rb.gravityScale = normalGravity;

        if (playerController != null)
            playerController.usingLadder = false;

        // Impulso al salir si estaba escalando y está en el aire.
        if (wasClimbing &&
            playerController != null &&
            !playerController.grounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                exitHop
            );
        }
    }
}
