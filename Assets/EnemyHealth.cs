using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    public GameObject experienceOrbPrefab;
    public int experienceValue = 10;
    
    private void Start()
    {
        currentHealth = maxHealth;
    }
    
    public void TakeDamage(int damage)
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