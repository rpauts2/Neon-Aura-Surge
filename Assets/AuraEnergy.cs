using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class AuraEnergy : MonoBehaviour
{
    [Header("Settings")]
    public float baseRadius = 2f;
    public float currentRadius;
    
    private CircleCollider2D pickupCollider;
    
    private void Awake()
    {
        pickupCollider = GetComponent<CircleCollider2D>();
        currentRadius = baseRadius;
        UpdateCollider();
    }
    
    public void IncreasePickupRadius(float multiplier)
    {
        currentRadius = baseRadius * (1f + multiplier);
        UpdateCollider();
    }
    
    private void UpdateCollider()
    {
        if (pickupCollider != null)
        {
            pickupCollider.radius = currentRadius;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Experience"))
        {
            // Handle experience pickup
            var xp = other.GetComponent<ExperienceOrb>();
            if (xp != null)
            {
                xp.Collect();
            }
        }
    }
}