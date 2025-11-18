using UnityEngine;

using UnityEngine;

public class ExperienceOrb : MonoBehaviour
{
    public int experienceValue = 1;  // Количество опыта в орбе
    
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