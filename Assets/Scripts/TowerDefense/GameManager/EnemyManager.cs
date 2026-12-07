using JetBrains.Annotations;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI startText;

    [SerializeField] private TextMeshProUGUI waveText;

    private EnemySpawner spawner;

    private GameManager gameManager;

    private IEnemyBase[] enemies;

    private float delay = 1.0f;

    private int waveOn = 1;

    private bool gameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawner = GetComponent<EnemySpawner>();
        gameManager = GetComponent<GameManager>();
        StartCoroutine(startFirstWave());
    }

    public IEnemyBase[] getActiveEnemies()
    {
        IEnemyBase[] newArr = new IEnemyBase[getNumEnemies()];
        int pos = 0;
        for(int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == default)
                continue;
            if (((MonoBehaviour)enemies[i]).gameObject.activeInHierarchy)
            {
                newArr[pos] = enemies[i];
                pos++;
            }
        }
        return newArr;
    }

    public void setGameOver()
    {
        gameOver = true;
        deleteAllEnemies();
    }

    private void FixedUpdate()
    {
        if (gameOver)
        {
            waveText.text = "";
            return;
        }
        enemies = spawner.getEnemies();
        enemies = getActiveEnemies();
        if (spawner.getWaveOver() && getNumEnemies() == 0)
        {
            gameManager.resetEnergy();
            deleteAllEnemies();
            waveOn++;
            waveText.text = "Wave: " + waveOn;
            spawner.spawnWave();
        }    
        
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != default)
                enemies[i].move();
        }
    }

    private int getNumEnemies()
    {
        int total = 0;

        for (int i = 0; i < enemies.Count(); i++)
        {
            if (enemies[i] == default)
                continue;
            if (((MonoBehaviour)enemies[i]).gameObject.activeInHierarchy)
            {
                total++;
            }
        }
        return total;
    }

    private void deleteAllEnemies()
    {
        for(int i = 0; i < enemies.Length; i++)
        {
            Destroy(((MonoBehaviour)enemies[i]).gameObject);
        }
    }

    private IEnumerator startFirstWave()
    {
        for (int i = 5; i > 0; i--)
        {
            startText.text = "Wave 1 Starts in: " + i;
            yield return new WaitForSeconds(delay);
        }
        startText.text = "BEGIN";
        yield return new WaitForSeconds(delay);
        startText.text = "";
        waveText.text = "Wave: " + waveOn;
        spawner.spawnWave();
    }
}
