
using UnityEngine;

[DisallowMultipleComponent]
public class FallDeathDetector : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Ladder playerLadder;
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private PlayerController2D playerController;

    [Header("Configuración de caída")]
    [SerializeField] private float fallDeathDistance = 20f;
    [SerializeField] private float groundedTolerance = 1.08f;

    [Header("Depuración")]
    [SerializeField] private bool showDebug = true;

    private float fallStartY;
    private float lastGroundedTime;
    private bool trackingFall;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<Health>();

        if(playerLadder == null)
            playerLadder = GetComponent<Ladder>();

        if (playerRb == null)
            playerRb = GetComponent<Rigidbody2D>();

        if (playerController == null)
            playerController = GetComponent<PlayerController2D>();

        if (playerHealth == null ||
            playerRb == null ||
            playerController == null)
        {
            Debug.LogError("FallDeathDetector: faltan referencias.", this);
            enabled = false;
            return;
        }

        if (playerController.grounded)
            lastGroundedTime = Time.time;

        if (showDebug)
            Debug.Log("FallDeathDetector iniciado correctamente.", this);
    }

    private void FixedUpdate()
    {
        if (playerHealth.IsDead)
            return;

        if (showDebug)
        {
            Debug.Log("FallDeathDetector: playerLadder.onLadder => " + playerLadder.onLadder);
            Debug.Log("FallDeathDetector: playerController.usingLadder => " + playerController.usingLadder);
            Debug.Log("FallDeathDetector: playerController.IsJumping => " + playerController.IsJumping);
        }

        // Ignorar los saltos voluntarios o interaccion con escaleras.
        if (playerController.IsJumping || playerController.usingLadder || playerLadder.onLadder)
        {
            Debug.Log("FallDeathDetector --> Ike esta saltando o interactuando en escaleras.");
            trackingFall = false;
            fallStartY = transform.position.y;
            lastGroundedTime = Time.time;
            return;
        }

        // Ike está sobre una plataforma.
        if (playerController.grounded)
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

        // Tolerancia para evitar falsas detecciones.
        if (Time.time - lastGroundedTime <= groundedTolerance)
            return;

        // Comenzar a medir cuando Ike cae.
        if (!trackingFall && playerRb.linearVelocity.y < 0f)
        {
            fallStartY = transform.position.y;
            trackingFall = true;

            if (showDebug)
                Debug.Log("Ike comenzó a caer desde: " + fallStartY, this);
        }

        if (!trackingFall || playerRb.linearVelocity.y >= 0f)
            return;

        float fallDistance = fallStartY - transform.position.y;

        if (showDebug)
        {
            Debug.Log("Ike: fallDistance => " + fallDistance);
            Debug.Log("Ike: fallDeathDistance => " + fallDeathDistance);
        }

        if (fallDistance >= fallDeathDistance)
        {
            trackingFall = false;

            Debug.LogWarning(
                "IKE MURIÓ POR CAÍDA. Distancia: " + fallDistance,
                this
            );

            Debug.Log("Caída: aplicando daño mediante PlayerController2D.");

            playerController.TakeDamage(playerHealth.Current);
        }
    }
}
