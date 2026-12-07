using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private float delay;
    private GameObject[,] waveSpawns;
    private GameObject start;

    private IEnemyBase[] enemies = new IEnemyBase[1];

    private int wave = 0;

    private int[] waveNumber;

    private float modifer = 0.05f;

    private bool waveOver = false;

      
    public void Start()
    {
        start = GameObject.FindGameObjectWithTag("Start");
        createWaves();

    }

    private void createWaves()
    {
        int maxWaves = 10;
        waveSpawns = new GameObject[maxWaves, 300];
        waveNumber = new int[maxWaves];

        for (int i = 0; i < 10; i++) //Creating Wave 1
            waveSpawns[0, i] = enemyPrefabs[0]; //basic enemy
        waveNumber[0] = 10;

        for (int i = 0; i < 15; i++) // Creating Wave 2
            waveSpawns[1, i] = enemyPrefabs[0]; //basic enemy
        for(int i = 0; i < 10; i++)
            waveSpawns[1, i + 15] = enemyPrefabs[1]; //tank Enemy
        waveNumber[1] = 25;

        for(int i = 0; i < 5; i++) //Creating Wave 3
        {
            for (int j = 0; j < 3; j++)
                waveSpawns[2, i * 5 + j] = enemyPrefabs[2]; //Speedy Enemy
            for(int j = 3; j < 5; j++)
                waveSpawns[2, i * 5 + j] = enemyPrefabs[1]; //tank Enemy
        }
        waveNumber[2] = 25;

        for (int i = 0; i < 20; i++) //Creating Wave 4
            waveSpawns[3, i] = enemyPrefabs[2]; // Speedy Enemy
        for(int i = 0; i < 10; i++)
            waveSpawns[3, i + 20] = enemyPrefabs[1];// tank enemy
        waveSpawns[3,30] = enemyPrefabs[3]; // Buffer enemy
        waveNumber[3] = 31;

        for(int i = 0; i < 5; i++)//Creating Wave 5
        {
            for(int j = 0; j < 3; j++)
                waveSpawns[4, i * 10 + j] = enemyPrefabs[1];// tank enemy
            waveSpawns[4, i * 10 + 3] = enemyPrefabs[3]; // Buffer Enemy
            for (int j = 4; j < 10; j++)
                waveSpawns[4, i * 10 + j] = enemyPrefabs[2]; // Speedy enemy
        }
        waveNumber[4] = 50;

        for(int i = 0; i < 20; i++) //Creating Wave 6
            waveSpawns[5, i] = enemyPrefabs[0]; //Basic Enemy
        for(int i = 0; i < 10; i++)
        {
            for(int j = 0; j < 4; j++)
                waveSpawns[5, i * 5 + j + 20] = enemyPrefabs[1]; // Tank Enemy
            waveSpawns[5, i * 5 + 4 + 20] = enemyPrefabs[3]; //buffer enemy
        }
        for (int i = 70; i < 100; i++)
            waveSpawns[5, i] = enemyPrefabs[2];//Speedy Enemy
        waveNumber[5] = 100;

        for(int i = 0; i < 5; i++) //Creating Wave 7
        {
            for(int j = 0; j < 9; j++)
                waveSpawns[6, i * 10 + j] = enemyPrefabs[0]; //Basic Enemy
            waveSpawns[6, i * 10 + 9] = enemyPrefabs[3]; // Bufffer Enemy
        }
        waveNumber[6] = 50;

        int num = 20; //Creating Wave 8
        for(int i = 0; i < num; i++)
        {
            for(int j = 0; j < 5; j++)
                waveSpawns[7, i * 10 + j] = enemyPrefabs[1]; //Tank Enemy
            waveSpawns[7, i * 10 + 5] = enemyPrefabs[3]; //Buffer Enemy
            for (int j = 5; j < 10; j++)
                waveSpawns[7, i * 10 + j] = enemyPrefabs[2];//Speedy Enemy
        }
        waveNumber[7] = 200;

        for(int i = 0; i < 6; i++) //Creating Wave 9
            waveSpawns[8, i] = enemyPrefabs[2]; //speedy enemy
        for (int i = 6; i < 11; i++)
            waveSpawns[8, i] = enemyPrefabs[1];// tank enemy
        for (int i = 11; i < 14; i++)
            waveSpawns[8, i] = enemyPrefabs[0]; //basic enemy
        for (int i = 14; i < 17; i++)
            waveSpawns[8, i] = enemyPrefabs[3]; // buffer enemy
        for (int i = 17; i < 24; i++)
            waveSpawns[8, i] = enemyPrefabs[2]; //speedy enemy
        for(int i = 24; i < 30; i++)
            waveSpawns[8, i] = enemyPrefabs[1];//tank enemy
        num = 30;
        for(int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 6; j++)
                waveSpawns[8, i * 15 + j + num] = enemyPrefabs[1];//tank enemy
            for (int j = 6; j < 10; j++)
                waveSpawns[8, i * 15 + j + num] = enemyPrefabs[3]; //buffer enemy
            for (int j = 10; j < 15; j++)
                waveSpawns[8, i * 15 + j + num] = enemyPrefabs[2]; //speedy enemy
        }//Count at 180
        for (int i = 180; i < 230; i++)
            waveSpawns[8, i] = enemyPrefabs[3]; //buffer enemy
        waveNumber[8] = 230;

        for(int i = 0; i < 30; i++) //creating Wave 10
        {
            for (int j = 0; j < 4; j++)
                waveSpawns[9, i * 10 + j] = enemyPrefabs[1];//tank enemy
            for (int j = 4; j < 7; j++)
                waveSpawns[9, i * 10 + j] = enemyPrefabs[3];//buffer enemy
            for (int j = 7; j < 10; j++)
                waveSpawns[9, i * 10 + j] = enemyPrefabs[1];//tank enemy
        }
        waveNumber[9] = 300;
    }

    private IEnumerator SpawnEnemies()
    {
        enemies = new IEnemyBase[waveNumber[wave]];
        for (int i = 0; i < waveNumber[wave]; i++)
        {

            enemies[i] = Instantiate(waveSpawns[wave,i], start.transform.position, Quaternion.identity).GetComponent<IEnemyBase>();

            enemies[i].changeModifier(modifer);

            yield return new WaitForSeconds(delay); //delay here

        }
        if (wave < waveSpawns.GetLength(0) - 1)
            wave++;
        waveOver = true;
    }

    public void spawnWave()
    {
        waveOver = false;
        if (wave >= waveSpawns.GetLength(0) - 1)
            modifer *= 2;
            
        StartCoroutine(SpawnEnemies());
    }

    public IEnemyBase[] getEnemies()
    {
        return enemies;
    }

    public int getWave()
    {
        return wave;
    }

    public bool getWaveOver()
    {
        return waveOver;
    }
}
