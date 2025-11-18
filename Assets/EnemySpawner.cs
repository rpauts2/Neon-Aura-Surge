using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public GameObject enemyPrefab;
        public int count;
        public float rate;
    }

    [Header("Wave Settings")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private float spawnRadius = 10f;

    private Transform player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        StartCoroutine(SpawnWaves());
    }

    private IEnumerator SpawnWaves()
    {
        yield return new WaitForSeconds(1f);

        while (true)
        {
            Wave wave = waves[Random.Range(0, waves.Length)];
            
            for (int i = 0; i < wave.count; i++)
            {
                SpawnEnemy(wave.enemyPrefab);
                yield return new WaitForSeconds(1f / wave.rate);
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private void SpawnEnemy(GameObject enemyPrefab)
    {
        if (player == null || enemyPrefab == null) return;

        Vector2 randomCircle = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 spawnPosition = player.position + new Vector3(randomCircle.x, randomCircle.y, 0f);
        
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    public static void RegisterEnemyDeath()
    {
        // Additional logic when enemy dies
    }
}