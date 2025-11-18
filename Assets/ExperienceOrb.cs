using UnityEngine;

public class ExperienceOrb : MonoBehaviour
{
    public float experienceValue = 1f;  // Количество опыта в орбе
    
    // Метод для сбора орба
    public void Collect()
    {
        var playerProgress = PlayerProgress.Instance;
        if (playerProgress != null)
        {
            playerProgress.AddXP(experienceValue);
        }
        Destroy(gameObject);
    }
}