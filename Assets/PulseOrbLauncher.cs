using UnityEngine;

// --- АКТИВНОЕ ОРУЖИЕ: PULSE ORB LAUNCHER
// Управляет логикой стрельбы, уровнем, уроном и перезарядкой.
public class PulseOrbLauncher : MonoBehaviour
{
    [Header("Настройки Оружия")]
    public GameObject pulseOrbPrefab; // Префаб снаряда Pulse Orb
    public float baseDamage = 15f;    // Базовый урон
    public float baseSpeed = 8f;      // Базовая скорость снаряда
    public float baseCooldown = 1.5f; // Начальная перезарядка (в секундах)

    [Header("Система Уровней")]
    public int maxLevel = 5;         // Максимальный уровень улучшения
    private int currentLevel = 0;    // Текущий уровень (начнётся с 1)

    // Параметры, зависящие от уровня
    private float currentDamage;
    private float currentCooldown;

    private float lastFireTime;

    void Start()
    {
        // Инициализация при старте
        LevelUp(); // Установим начальный уровень 1 и применим стартовые характеристики
        lastFireTime = Time.time;
    }

    void Update()
    {
        // Проверяем, можно ли стрелять (только если уровень > 0)
        if (currentLevel > 0 && Time.time > lastFireTime + currentCooldown)
        {
            Fire();
            lastFireTime = Time.time;
        }
    }

    // --- ЛОГИКА СТРЕЛЬБЫ ---
    void Fire()
    {
        // 1. Создание снаряда в позиции игрока
        GameObject projectileGO = Instantiate(pulseOrbPrefab, transform.position, Quaternion.identity);

        // 2. Инициализация снаряда
        // Предполагается, что на префабе есть скрипт PulseOrbProjectile
        if (projectileGO.TryGetComponent<FireboltProjectile>(out var projectile)) // Используем FireboltProjectile для совместимости
        {
            // Для Pulse Orb просто выстрелим в случайном направлении, как и Firebolt
            Vector3 fireDirection = GetRandomDirection();
            projectile.Initialize(currentDamage, baseSpeed, 1.5f, fireDirection); 
        }
        else
        {
            Debug.LogError("Префаб снаряда PulseOrb не содержит компонента FireboltProjectile (или PulseOrbProjectile)!");
            Destroy(projectileGO);
        }
    }

    // Получение случайного направления для стрельбы (пока нет логики прицеливания)
    private Vector3 GetRandomDirection()
    {
        float angle = Random.Range(0f, 360f);
        return new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0f);
    }

    // --- ИСПРАВЛЕНИЕ #6: МЕТОДЫ УЛУЧШЕНИЯ ДЛЯ UIMANAGER ---

    // Повышает уровень оружия, вызывается UIManager'ом
    public void LevelUp()
    {
        if (currentLevel < maxLevel)
        {
            currentLevel++;
            ApplyLevelStats();
            Debug.Log($"PulseOrbLauncher повышен до уровня {currentLevel}. Урон: {currentDamage:F2}, Кулдаун: {currentCooldown:F2}s");
        }
        else
        {
            Debug.LogWarning("PulseOrbLauncher уже на максимальном уровне.");
        }
    }

    // Возвращает текущий уровень, вызывается UIManager'ом
    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    // Применение характеристик в зависимости от уровня
    private void ApplyLevelStats()
    {
        // Прирост характеристик:
        // Урон: +20% за уровень (как в FireboltWeapon)
        currentDamage = baseDamage * (1f + (currentLevel - 1) * 0.2f); 

        // Перезарядка: -10% за уровень (становится быстрее)
        float cooldownMultiplier = 1f - (currentLevel - 1) * 0.1f;
        currentCooldown = baseCooldown * Mathf.Max(0.1f, cooldownMultiplier); // Не дадим перезарядке упасть ниже 10%
    }
}