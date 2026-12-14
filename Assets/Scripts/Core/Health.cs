using UnityEngine;
using UnityEngine.Events;
public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public UnityEvent onDeath = new UnityEvent();
    public float Current { get; private set; }
    public bool IsDead => Current <= 0f;
    public event System.Action<float, float> OnChanged; // (actual, maximo)
    void Awake() { Current = maxHealth; }

    //void Update()
    //{
    //    Debug.Log($"Health::Update() => {Current}");
    //}
    public void SetCurrent(float value)
    {
        //Debug.Log("SetCurrent(float value [" + value + "])");
        Current = Mathf.Clamp(value, 0f, maxHealth);
        OnChanged?.Invoke(Current, maxHealth);
    }
   public void TakeDamage(float amount)
    {
        Debug.Log($"Health.TakeDamage: amount={amount}, Current={Current}");

        if (IsDead || amount <= 0f)
        {
            Debug.LogWarning("Health.TakeDamage cancelado.");
            return;
        }

        Current = Mathf.Max(0f, Current - amount);

        OnChanged?.Invoke(Current, maxHealth);

        Debug.Log($"Salud actualizada: {Current}");

        if (Current <= 0f)
        {
            Debug.Log("Health: ejecutando evento onDeath.");

            onDeath?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        //Debug.Log("Heal(float amount [" + amount + "])");
        if (IsDead) return;
        Current = Mathf.Min(maxHealth, Current + amount);
        OnChanged?.Invoke(Current, maxHealth);
    }
}
