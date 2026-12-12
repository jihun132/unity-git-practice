using Unity.Multiplayer.PlayMode;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [SerializeField] private GameObject EnemyPrefab;

    private GameObject currentEnemy;

    private void Start()
    {
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        if (EnemyPrefab == null)
        {
            Debug.LogWarning("EnemySpawnManager: EnemyPrefab이 연결되지 않았습니다.");
            return;
        }

        currentEnemy = Instantiate(EnemyPrefab, transform.position, transform.rotation);
    }


}
