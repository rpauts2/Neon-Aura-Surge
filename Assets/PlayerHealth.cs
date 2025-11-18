using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float healthRegenPerSecond = 0f;

    [Header("Events")]
    public UnityEvent<float, float> OnHealthChanged;
    public UnityEvent OnDeath;

    private float currentHealth;
    private PlayerProgress playerProgress;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Start()
    {
        playerProgress = PlayerProgress.Instance;

        // Sync with PlayerProgress if available
        if (playerProgress != null)
        {
            maxHealth = playerProgress.maxHealth;
            currentHealth = playerProgress.currentHealth;
        }
        else
        {
            currentHealth = maxHealth;
        }

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    void Update()
    {
        // Get health regen from PlayerProgress if available
        float effectiveRegen = healthRegenPerSecond;
        if (playerProgress != null && playerProgress.healthRegen > 0)
        {
            effectiveRegen = playerProgress.healthRegen * maxHealth;
        }

        // Health regeneration
        if (effectiveRegen > 0 && currentHealth < maxHealth)
        {
            Heal(effectiveRegen * Time.deltaTime);
        }

        // Sync health to PlayerProgress
        if (playerProgress != null)
        {
            playerProgress.currentHealth = currentHealth;
            playerProgress.maxHealth = maxHealth;
        }
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    public void Heal(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    public void IncreaseMaxHealth(float amount)
    {
        maxHealth += amount;
        currentHealth += amount;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    private void Die()
    {
        OnDeath?.Invoke();
        // Add death logic here
        Debug.Log("Player Died!");
    }
}