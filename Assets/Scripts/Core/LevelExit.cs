using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Salida de nivel: el jugador debe estar en la zona y pulsar E.
/// Mantiene los requisitos originales (flag e ítem) y CompleteLevel.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelExit : MonoBehaviour
{
    public string nextScene = "DeadGarden"; // Level 2
    public string requiredFlag; // ej. "boss1_dead"
    public string requiredItem; // ej. "card_blue"

    [SerializeField] private string promptMessage = "Press E para abrir";

    [Header("Punto de aparición")]
    public string destinationSpawnId;

    private GameObject player;
    private bool used;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        player = other.gameObject;
        HUDController.Msg(promptMessage);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == player) player = null;
    }

    private void Update()
    {
        if (player == null || used) return;
        if (!InteractPressed()) return;

        if (!string.IsNullOrEmpty(requiredFlag) && !GameManager.I.HasFlag(requiredFlag))
        { HUDController.Msg("The elevator has no power."); return; }

        var inv = player.GetComponent<PlayerInventory>();
        if (!string.IsNullOrEmpty(requiredItem) && (inv == null || !inv.Has(requiredItem)))
        { HUDController.Msg("You need an access card."); return; }

        used = true;
        Debug.Log("nextScene: "+nextScene+", destinationSpawnId: "+destinationSpawnId);
        GameManager.I.CompleteLevel(player, nextScene, destinationSpawnId);
    }

    private static bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}