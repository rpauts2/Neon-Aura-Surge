using UnityEngine;

public class FireboltProjectile : MonoBehaviour
{
    public float speed = 10f;
    public float damage = 10f;
    public float lifetime = 2f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 direction, float damage, float speed)
    {
        if (rb != null)
        {
            rb.linearVelocity = direction.normalized * speed;
        }
        
        this.damage = damage;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var enemy = other.GetComponent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage((int)damage);  // Convert float to int if needed
            Destroy(gameObject);
        }
    }
}