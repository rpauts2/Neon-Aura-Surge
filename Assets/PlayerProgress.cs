using UnityEngine;
using System.Collections.Generic;
using System.Linq; // Add this for LINQ methods

public class PlayerProgress : MonoBehaviour
{
    public static PlayerProgress Instance { get; private set; }
    
    [Header("Настройки уровня")]
    public int currentLevel = 1;
    public float currentXP = 0f;
    public float xpToNextLevel = 100f;
    public float xpMultiplier = 1f;
    public float xpGrowthRate = 1.5f;
    public float basePickupRadius = 2f;
    public float currentPickupRadius;
    private float pickupRadiusMultiplier = 1f;
    
    [Header("Характеристики")]
    public float currentHealth = 100f;
    public float maxHealth = 100f;
    public float damageMultiplier = 1f;
    public float speedMultiplier = 1f;
    public float attackSpeedMultiplier = 1f;
    public float criticalChance = 0f;
    public float healthRegen = 0f;
    
    [Header("Улучшения")]
    public List<UpgradeOption> availableUpgrades = new List<UpgradeOption>();
    private List<int> previouslySelectedUpgrades = new List<int>();
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            currentPickupRadius = basePickupRadius;
            InitializeUpgrades();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializeUpgrades()
    {
        // Инициализация списка доступных улучшений
        availableUpgrades = new List<UpgradeOption>
        {
            new UpgradeOption
            {
                name = "Увеличение здоровья",
                description = "Максимальное здоровье +20%",
                type = UpgradeType.Health,
                value = 0.2f
            },
            new UpgradeOption
            {
                name = "Увеличение урона",
                description = "Урон +15%",
                type = UpgradeType.Damage,
                value = 0.15f
            },
            new UpgradeOption
            {
                name = "Увеличение скорости",
                description = "Скорость передвижения +10%",
                type = UpgradeType.Speed,
                value = 0.1f
            },
            new UpgradeOption
            {
                name = "Увеличение скорости атаки",
                description = "Скорость атаки +15%",
                type = UpgradeType.AttackSpeed,
                value = 0.15f
            },
            new UpgradeOption
            {
                name = "Критический удар",
                description = "Шанс критического удара +5%",
                type = UpgradeType.CriticalChance,
                value = 0.05f
            },
            new UpgradeOption
            {
                name = "Регенерация здоровья",
                description = "Восстановление здоровья +1% в секунду",
                type = UpgradeType.HealthRegen,
                value = 0.01f
            },
            new UpgradeOption
            {
                name = "Увеличение радиуса сбора",
                description = "Радиус сбора предметов +20%",
                type = UpgradeType.PickupRadius,
                value = 0.2f
            },
            new UpgradeOption
            {
                name = "Увеличение опыта",
                description = "Получаемый опыт +15%",
                type = UpgradeType.ExperienceGain,
                value = 0.15f
            }
        };
    }
    
    public void AddXP(float amount)
    {
        currentXP += amount * xpMultiplier;
        if (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
    }
    
    private void LevelUp()
    {
        currentLevel++;
        currentXP -= xpToNextLevel;
        xpToNextLevel = Mathf.Round(xpToNextLevel * xpGrowthRate);
        
        // Показываем меню улучшений
        UIManager.Instance?.ShowLevelUpMenu();
    }
    
    public List<UpgradeOption> GetAvailableUpgrades(int count)
    {
        // Фильтруем уже выбранные улучшения
        var available = availableUpgrades
            .Where(u => !previouslySelectedUpgrades.Contains(u.GetHashCode()))
            .ToList();
            
        // Если улучшений меньше, чем нужно, сбрасываем историю
        if (available.Count < count)
        {
            previouslySelectedUpgrades.Clear();
            available = availableUpgrades.ToList();
        }
        
        // Выбираем случайные улучшения
        return available
            .OrderBy(x => Random.value)
            .Take(count)
            .ToList();
    }
    
    public void ApplyUpgrade(UpgradeOption upgrade)
    {
        switch (upgrade.type)
        {
            case UpgradeType.Health:
                maxHealth *= (1 + upgrade.value);
                currentHealth = maxHealth;
                break;
            case UpgradeType.Damage:
                damageMultiplier += upgrade.value;
                break;
            case UpgradeType.Speed:
                speedMultiplier += upgrade.value;
                break;
            case UpgradeType.AttackSpeed:
                attackSpeedMultiplier += upgrade.value;
                break;
            case UpgradeType.CriticalChance:
                criticalChance += upgrade.value;
                break;
            case UpgradeType.HealthRegen:
                healthRegen += upgrade.value;
                break;
            case UpgradeType.PickupRadius:
                AddAttractionRadiusBonus(upgrade.value);
                break;
            case UpgradeType.ExperienceGain:
                xpMultiplier += upgrade.value;
                break;
        }
        
        // Добавляем в историю выбранных улучшений
        previouslySelectedUpgrades.Add(upgrade.GetHashCode());
        
        // Обновляем UI
        UIManager.Instance?.UpdateUI();
    }
    
    public void AddAttractionRadiusBonus(float bonus)
    {
        // Накапливаем бонус правильно
        pickupRadiusMultiplier += bonus;
        currentPickupRadius = basePickupRadius * pickupRadiusMultiplier;

        // Обновляем радиус сбора у AuraEnergy
        var aura = FindObjectOfType<AuraEnergy>();
        if (aura != null)
        {
            aura.IncreasePickupRadius(pickupRadiusMultiplier - 1f);
        }
    }
    
    public float GetCurrentPickupRadius()
    {
        return currentPickupRadius;
    }
}