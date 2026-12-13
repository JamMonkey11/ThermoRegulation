using UnityEngine;
using System.Collections.Generic;

public class EnemySpawnManager : MonoBehaviour
{
    public static EnemySpawnManager instance {get; private set;}

    public List<EnemySpawnerLogic> enemySpawners;

    private float timer, spawnMultiplier;
    public List<GameObject> commonEnemies, rareEnemies, veryRareEnemies;
    
    public void AddSpawner(EnemySpawnerLogic spawner)
    {
        enemySpawners.Add(spawner);
    }

    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        spawnMultiplier = Mathf.Pow(2, PlayerLogic.logicInstance.stage);
        int iteration = 0;
        while(true)
        {
            if(iteration < 18 * spawnMultiplier)
            {
                int index = Random.Range(0, enemySpawners.Count);
                Destroy(enemySpawners[index].gameObject);
                enemySpawners.RemoveAt(index);
            }else
            {
                break;
            }
            iteration++;
        }
    }
    
    // Works!
    void Update()
    {
        timer += Time.deltaTime * spawnMultiplier;
        if(timer >= 0)
        {
            float enemyValue = Random.Range(0, 11);
            if(enemyValue == 11)
            {
                timer -= 10f;
                Spawn(veryRareEnemies[Random.Range(0, veryRareEnemies.Count)]);                
            }else if(enemyValue >= 8)
            {
                timer -= 4f;
                Spawn(rareEnemies[Random.Range(0, rareEnemies.Count)]);
            }else
            {
                timer -= 1f;
                Spawn(commonEnemies[Random.Range(0, commonEnemies.Count)]);
            }
        }
    }
    void Spawn(GameObject spawnedEnemy)
    {
        enemySpawners[Random.Range(0, enemySpawners.Count)].SpawnEnemy(spawnedEnemy);
    }
}
