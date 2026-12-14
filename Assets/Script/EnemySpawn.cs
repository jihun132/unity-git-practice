using Unity.Multiplayer.PlayMode;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [Header("스폰 설정")]
    [SerializeField] private GameObject EnemyPrefab;
    [SerializeField] private Transform[] spawnPoints = new Transform[3];

    public static EnemySpawn Instance { get; private set; }
    [SerializeField] private float respawnDelay = 0.5f;

    private bool isRespawning = false;

    private GameObject currentEnemy;
    public int Live_Enemy;

    private void Start()
    {
        SpawnInitialThree();
    }

    public void EnemyDie()
    {
        SpawnOneAtRandomPoint();
    }

    // 처음 3마리(A, B, C) 동시 생성
    private void SpawnInitialThree()
    {
        if (EnemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            return;

        int count = Mathf.Min(3, spawnPoints.Length);
        for (int i = 0; i < count; i++)
        {
            if (spawnPoints[i] != null)
            {
                Instantiate(EnemyPrefab, spawnPoints[i].position, spawnPoints[i].rotation);
            }
        }
    }

    //public void SpawnEnemy()
    //{
    //    if (EnemyPrefab == null)
    //    {
    //        Debug.LogWarning("EnemySpawnManager: EnemyPrefab이 연결되지 않았습니다.");
    //        return;
    //    }

    //    currentEnemy = Instantiate(EnemyPrefab, transform.position, transform.rotation);
    //}

    // Enemy가 죽을 때 호출할 메서드
    //public void RequestRespawnOne()
    //{
    //    Death_Screen.Instance.Show();
    //}

    public void Update()
    {

    }

    // 3개 스폰 포인트 중 랜덤 1곳에 1마리 생성
    private void SpawnOneAtRandomPoint()
    {
        if (EnemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            return;

        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform targetPoint = spawnPoints[randomIndex];

        if (targetPoint != null)
        {
            Instantiate(EnemyPrefab, targetPoint.position, targetPoint.rotation);
        }
    }
}
