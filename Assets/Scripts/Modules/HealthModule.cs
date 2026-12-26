using System;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class HealthModule : MonoBehaviour, IDamageable
{
    public event System.Action<float, float> OnChanged;

    [SerializeField] private int maxHealth;
    [SerializeField] private MovementModule movementModule;
    [SerializeField, Range(0f, 1f)] private float blockDamage = 0.1f;


    private int currentHealth;
    private bool isDead;

    public event Action Died;
    public event Action Hurt;

    public bool isBlocking { get; set;}
    public bool isInvinciblle {  get; set;}

    public float Current => currentHealth;
    public float Max => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
        if (movementModule == null) movementModule = GetComponent<MovementModule>();
    }

    public void TakeDamage(int damage, Transform source)
    {
        bool frontal = IsFrontal(source);
        float dx = source != null ? source.position.x - transform.position.x : 0f;
        Debug.Log($"{name} isBlocking={isBlocking} frontal={frontal} facingRight={movementModule.FacingRight} dx={dx:F2} source={(source != null ? source.name : "null")}");

        if (isDead || isInvinciblle) return;

        bool blocked = isBlocking && IsFrontal(source);
        if (blocked)
            damage = Mathf.RoundToInt(damage * blockDamage);

        currentHealth = Mathf.Max(0, currentHealth - damage);

        OnChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (!blocked)
            Hurt?.Invoke();
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        Died?.Invoke();
    }

    private bool IsFrontal(Transform source)
    {
        if (source == null || movementModule == null) return false;

        float dx = source.position.x - transform.position.x;
        return dx >= 0f ? movementModule.FacingRight : !movementModule.FacingRight;
    }

    public bool IsDead => isDead;
}
