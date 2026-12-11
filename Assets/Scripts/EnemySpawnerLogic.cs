using UnityEngine;

public class EnemySpawnerLogic : MonoBehaviour
{
    void Start()
    {
        EnemySpawnManager.instance.AddSpawner(this); // Add to the overall spawner list
    }

    public void SpawnEnemy(GameObject enemy)
    {
        Instantiate(enemy, transform.position, Quaternion.identity);
    }
}
