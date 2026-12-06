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

    private IEnemyBase[] enemies;

    private float delay = 1.0f;

    private int waveOn = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawner = GetComponent<EnemySpawner>();
        StartCoroutine(startFirstWave());
    }

    private void FixedUpdate()
    {
        enemies = spawner.getEnemies();
        if (spawner.getWaveOver() && getNumEnemies() == 0)
        {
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
