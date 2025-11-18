using UnityEngine;

// GlitcherMover.cs - Движение врага Glitcher к игроку с нанесением урона при контакте
public class GlitcherMover : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float contactDamage = 10f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                playerHealth.TakeDamage(contactDamage * Time.deltaTime);
            }
        }
    }
}