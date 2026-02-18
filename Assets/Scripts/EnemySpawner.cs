using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Config")]
    public GameObject enemyPrefab;
    public GameObject enemyQuick;
    public GameObject enemyStrong;

    public Transform[] spawnPoints;
    public float spawningInterval = 2.0f;
    public int spawnOccurrenceLevelUp = 10;
    public float difficultyMultiplier = 0.9f;

    private int lvlUpCounter;
    private float timer;

    private void Awake()
    {
        lvlUpCounter = spawnOccurrenceLevelUp;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            SpawnEnemy();
            timer = spawningInterval;

            lvlUpCounter--;
            if (lvlUpCounter <= 0)
            {
                lvlUpCounter = spawnOccurrenceLevelUp;
                spawningInterval = spawningInterval * difficultyMultiplier;
            }
        }
    }

    private void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];
        {
            int RandomIndex = Random.Range(0, 10);

            if (RandomIndex < 9)
            {
                Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
            }
            else if (RandomIndex > 8)
            {
                Instantiate(enemyQuick, spawnPoint.position, Quaternion.identity);
            }
            else 
            {
                Instantiate(enemyStrong, spawnPoint.position, Quaternion.identity);
            }
        }
    }
}




