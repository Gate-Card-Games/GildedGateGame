using UnityEngine;

public class ArrowmenTower : TowerBase
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        setAttack(10);
        setAttackSpeed(0.8f);
        setRange(10);
    }


}
