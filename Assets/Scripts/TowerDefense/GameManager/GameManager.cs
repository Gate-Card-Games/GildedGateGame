using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using System.Linq;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gameOverText;

    [SerializeField] private TextMeshProUGUI healthText;

    [SerializeField] private TextMeshProUGUI energyText;
    [SerializeField] private GameObject menuButton;

    private NexusHealth health;

    private EnemyManager enemies;

    private List<TowerBase> towers;

    private List<bool> canAttack;

    private int energy = 3;


    private void Start()
    {
        health = GameObject.FindWithTag("End").GetComponent<NexusHealth>();

        enemies = GetComponent<EnemyManager>();

        towers = new List<TowerBase>();

        canAttack = new List<bool>();

        menuButton.SetActive(false);
    }

    private void FixedUpdate()
    {
        if(health.getHealth() <= 0)
        {
            gameOverText.text = "GAME OVER";
            healthText.text = "";
            energyText.text = "";

            enemies.setGameOver();
            menuButton.SetActive(true);


            return;
        }
        healthText.text = "Nexus Health: " + health.getHealth();

        energyText.text = "Energy: " + energy;

        for(int i = 0; i < towers.Count(); i++)
        {
            if (canAttack[i])
            {
                StartCoroutine(towerAttack(towers[i], i));
                canAttack[i] = false;
            }

        }



    }

    public int getEnergy()
    {
        return energy;
    }

    public void changeEnergy(int amount)
    {
        energy -= amount;
        if (energy < 0)
            energy = 0;
    }

    public void resetEnergy()
    {
        energy = 3;
    }

    public void addTower(TowerBase tower)
    {
        towers.Add(tower);
        canAttack.Add(true);
    }

    private IEnumerator towerAttack(TowerBase tower,int pos)
    {
        
        yield return new WaitForSeconds(tower.getAttackSpeed());

        IEnemyBase[] enemyArr = enemies.getActiveEnemies();
        tower.clearEnemiesInRange();

        foreach (IEnemyBase enemy in enemyArr) 
        {
            tower.addEnemyToList(enemy);
        }
        if (tower.getClosestEnemy() == default)
            Debug.Log("No closest Enemy");
        else
        {
            tower.Attack(tower.getClosestEnemy());
        }
        canAttack[pos] = true;
    }
}
