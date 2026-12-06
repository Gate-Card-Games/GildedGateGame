using UnityEngine;

public class EnemyBuffer : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        IEnemyBase enemy = other.gameObject.GetComponent<IEnemyBase>();

        if(!(enemy == null))
        {
            enemy.changeModifier(2);
        }
    }
}
