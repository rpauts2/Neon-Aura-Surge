using UnityEngine;

// --- АКТИВНОЕ ОРУЖИЕ: FIREBOLT
// Управляет логикой стрельбы, уровнем, уроном и перезарядкой.
public class FireboltWeapon : MonoBehaviour
{
    [Header("Настройки Оружия")]
    public float baseDamage = 10f; 
    public float baseSpeed = 10f;  
    public float baseLifetime = 1f;
    public float baseCooldown = 2f; // Начальная перезарядка (в секундах)
    public GameObject projectilePrefab; // Ссылка на префаб FireboltProjectile
    public float searchRadius = 10f; // Радиус поиска ближайшего врага (НОВОЕ)

    [Header("Система Уровней")]
    public int maxLevel = 5;
    private int currentLevel = 0;

    // Параметры, зависящие от уровня
    private float currentDamage;
    private float currentCooldown;

    private float lastFireTime;

    void Start()
    {
        // Инициализация при старте
        LevelUp(); // Установим начальный уровень 1
        lastFireTime = Time.time;
    }

    void Update()
    {
        if (currentLevel > 0)
        {
            // Проверяем, можно ли стрелять
            if (Time.time > lastFireTime + currentCooldown)
            {
                Fire();
                lastFireTime = Time.time;
            }
        }
    }

    // --- ЛОГИКА СТРЕЛЬБЫ ---
    private void Fire()
    {
        // Получаем направление к ближайшему врагу
        Vector3 direction = FindNearestEnemyDirection();

        // Стреляем, только если нашли врага (направление не Vector3.zero)
        if (direction == Vector3.zero)
        {
            // Debug.Log("Firebolt: Враги не найдены в радиусе.");
            return; 
        }

        // 1. Создаем снаряд
        // Instantiating at the weapon's (player's) position
        GameObject projectileGO = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

        // 2. Инициализируем его
        if (projectileGO.TryGetComponent<FireboltProjectile>(out var projectile))
        {
            projectile.Initialize(currentDamage, baseSpeed, baseLifetime, direction);
        }
        else
        {
            Debug.LogError("Префаб снаряда Firebolt не содержит компонента FireboltProjectile!");
            Destroy(projectileGO);
        }
    }
    
    // Получение направления к ближайшему врагу (НОВОЕ)
    private Vector3 FindNearestEnemyDirection()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, searchRadius, LayerMask.GetMask("Enemy"));
        
        if (enemies.Length == 0)
        {
            return Vector3.zero; // Никого не нашли
        }

        Transform nearestEnemy = null;
        float minDistance = float.MaxValue;

        foreach (var enemyCollider in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemyCollider.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemyCollider.transform;
            }
        }
        
        if (nearestEnemy != null)
        {
            return (nearestEnemy.position - transform.position).normalized;
        }

        return Vector3.zero;
    }
    
    // --- СИСТЕМА ПОВЫШЕНИЯ УРОВНЯ ---
    public void LevelUp()
    {
        if (currentLevel < maxLevel)
        {
            currentLevel++;
            ApplyLevelStats();
            Debug.Log($"Firebolt повышен до уровня {currentLevel}. Урон: {currentDamage}, Кулдаун: {currentCooldown:F2}s");
        }
    }

    // Применение характеристик в зависимости от уровня
    private void ApplyLevelStats()
    {
        // Увеличение урона (например, +20% за уровень)
        currentDamage = baseDamage * (1f + (currentLevel - 1) * 0.2f); 

        // Уменьшение перезарядки (например, -10% за уровень)
        currentCooldown = baseCooldown * (1f - (currentLevel - 1) * 0.1f);
        
        // НОВОЕ: Увеличение радиуса поиска
        searchRadius = 10f + (currentLevel - 1) * 1.0f; 

        // Убедимся, что кулдаун не станет слишком низким
        if (currentCooldown < 0.2f) currentCooldown = 0.2f;
    }

    // Геттер для получения текущего уровня (полезно для UI)
    public int GetCurrentLevel()
    {
        return currentLevel;
    }
}