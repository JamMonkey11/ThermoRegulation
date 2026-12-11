using UnityEngine;
using System.Collections.Generic;

public class EnemySpawnManager : MonoBehaviour
{
    public static EnemySpawnManager instance {get; private set;}

    private List<EnemySpawnerLogic> enemySpawners;

    // private float timertester;
    // public GameObject testenemy;
    
    public void AddSpawner(EnemySpawnerLogic spawner)
    {
        enemySpawners.Add(spawner);
    }

    void Awake()
    {
        if(instance == null)  instance = this;
    }
    
    // Works!
    // void Update()
    // {
    //     timertester += Time.deltaTime;
    //     if(timertester >= 5)
    //     {
    //         timertester -= 5;
    //         foreach (EnemySpawnerLogic spawner in enemySpawners)
    //         {
    //             spawner.SpawnEnemy(testenemy);
    //         }
    //     }
    // }
}
