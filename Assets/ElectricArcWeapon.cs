using UnityEngine;

public class ElectricArcWeapon : MonoBehaviour
{
    public float damage = 8f;  // Изменено с int на float
    public float range = 10f;
    public float cooldown = 0.5f;
    private float lastFireTime;

    private void Update()
    {
        if (Input.GetButton("Fire1") && Time.time > lastFireTime + cooldown)
        {
            lastFireTime = Time.time;
            Fire();
        }
    }

    private void Fire()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, range))
        {
            var enemy = hit.collider.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage((int)damage);  // Явное приведение к int, если нужно
            }
        }
    }

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }
}