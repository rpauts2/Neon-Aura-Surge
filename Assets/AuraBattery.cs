using UnityEngine;

public class AuraBattery : MonoBehaviour
{
    public float radiusIncrease = 0.25f;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var playerProgress = PlayerProgress.Instance;
            if (playerProgress != null)
            {
                playerProgress.AddAttractionRadiusBonus(radiusIncrease);
            }
            Destroy(gameObject);
        }
    }
}