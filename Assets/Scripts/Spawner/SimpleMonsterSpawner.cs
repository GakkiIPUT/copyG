using UnityEngine;

public class SimpleMonsterSpawner : MonoBehaviour
{
    public string monsterName;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
