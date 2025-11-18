using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    public GameObject experienceOrbPrefab;
    public float experienceValue = 10f;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    private void Die()
    {
        // Спавним орб опыта
        if (experienceOrbPrefab != null)
        {
            var orb = Instantiate(experienceOrbPrefab, transform.position, Quaternion.identity);
            var xpComponent = orb.GetComponent<ExperienceOrb>();
            if (xpComponent != null)
            {
                xpComponent.experienceValue = experienceValue;
            }
        }
        
        Destroy(gameObject);
    }
}