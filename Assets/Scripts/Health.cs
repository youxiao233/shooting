using System;
using UnityEngine;

[DisallowMultipleComponent]
public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int currentHealth = 3;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;

    private bool hasDied;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        hasDied = currentHealth <= 0;
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || hasDied)
        {
            return;
        }

        SetCurrentHealth(currentHealth - amount);

        if (currentHealth <= 0 && !hasDied)
        {
            hasDied = true;
            OnDied?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        SetCurrentHealth(currentHealth + amount);

        if (currentHealth > 0)
        {
            hasDied = false;
        }
    }

    private void SetCurrentHealth(int value)
    {
        int previousHealth = currentHealth;
        currentHealth = Mathf.Clamp(value, 0, maxHealth);

        if (currentHealth != previousHealth)
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
}
