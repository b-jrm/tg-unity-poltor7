
using UnityEngine;

[DisallowMultipleComponent]
public class FallDeathDetector : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private Transform groundCheck;

    [Header("Detección del suelo")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.35f, 0.12f);
    [SerializeField] private float groundedTolerance = 0.08f;

    [Header("Configuración de caída")]
    [SerializeField] private float fallDeathDistance = 4f;

    [Header("Depuración")]
    [SerializeField] private bool showDebug = true;

    private float fallStartY;
    private float lastGroundedTime;
    private bool trackingFall;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<Health>();

        if (playerRb == null)
            playerRb = GetComponent<Rigidbody2D>();

        if (playerHealth == null || playerRb == null || groundCheck == null)
        {
            Debug.LogError("FallDeathDetector: faltan referencias.", this);
            enabled = false;
            return;
        }

        if (IsGrounded())
        {
            lastGroundedTime = Time.time;
        }
        else
        {
            // Ike comienza la escena en el aire.
            fallStartY = transform.position.y;
            trackingFall = true;
        }

        if (showDebug)
            Debug.Log("FallDetector iniciado.", this);
    }

    private void FixedUpdate()
    {
        if (playerHealth.IsDead)
            return;

        bool grounded = IsGrounded();

        // Confirmar contacto estable con el suelo.
        if (grounded)
        {
            lastGroundedTime = Time.time;

            if (trackingFall)
            {
                trackingFall = false;

                if (showDebug)
                    Debug.Log("Ike aterrizó. Caída reiniciada.", this);
            }

            return;
        }

        // Permitir pequeños errores de detección.
        if (Time.time - lastGroundedTime <= groundedTolerance)
            return;

        // Comenzar a medir cuando Ike realmente desciende.
        if (!trackingFall && playerRb.linearVelocity.y < 0f)
        {
            fallStartY = transform.position.y;
            trackingFall = true;

            if (showDebug)
                Debug.Log("Ike comenzó a caer. Altura: " + fallStartY, this);
        }

        if (!trackingFall || playerRb.linearVelocity.y >= 0f)
            return;

        float fallDistance = fallStartY - transform.position.y;

        if (fallDistance >= fallDeathDistance)
        {
            trackingFall = false;

            Debug.LogWarning(
                "IKE MURIÓ POR CAÍDA. Distancia: " + fallDistance,
                this
            );

            playerHealth.TakeDamage(playerHealth.Current);
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapBox(
            groundCheck.position,
            groundCheckSize,
            0f,
            groundLayer
        ) != null;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireCube(
            groundCheck.position,
            groundCheckSize
        );
    }
}
