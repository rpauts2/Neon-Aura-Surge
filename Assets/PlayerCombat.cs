using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    public float attackDamage = 10f;
    public float attackRange = 1.5f;
    public float attackCooldown = 0.5f;
    public LayerMask enemyLayer;

    private float lastAttackTime;
    private PlayerProgress playerProgress;

    private void Start()
    {
        playerProgress = PlayerProgress.Instance;
    }

    private void Update()
    {
        // Auto-attack nearest enemy
        if (Time.time >= lastAttackTime + GetModifiedCooldown())
        {
            TryAttack();
        }
    }

    private void TryAttack()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

        if (enemies.Length > 0)
        {
            // Find nearest enemy
            Collider2D nearestEnemy = null;
            float minDistance = float.MaxValue;

            foreach (var enemy in enemies)
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestEnemy = enemy;
                }
            }

            if (nearestEnemy != null)
            {
                Attack(nearestEnemy.gameObject);
            }
        }
    }

    private void Attack(GameObject target)
    {
        lastAttackTime = Time.time;

        float finalDamage = GetModifiedDamage();

        // Apply critical hit
        if (playerProgress != null && Random.value < playerProgress.criticalChance)
        {
            finalDamage *= 2f; // Critical hit multiplier
        }

        // Deal damage to enemy
        var enemyHealth = target.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage((int)finalDamage);
        }
    }

    private float GetModifiedDamage()
    {
        if (playerProgress != null)
        {
            return attackDamage * playerProgress.damageMultiplier;
        }
        return attackDamage;
    }

    private float GetModifiedCooldown()
    {
        if (playerProgress != null)
        {
            return attackCooldown / playerProgress.attackSpeedMultiplier;
        }
        return attackCooldown;
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize attack range in editor
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
