using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("스폰 설정")]
    [Tooltip("게임 시작 시 생성할 플레이어 프리팹")]
    public GameObject playerPrefab;

    [Tooltip("플레이어가 등장할 위치들 (비워두면 이 오브젝트 위치 사용)")]
    public Transform[] spawnPoints;

    [Tooltip("여러 스폰 포인트 중 무작위로 선택할지 여부")]
    public bool randomSpawn = false;

    void Start()
    {
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        if (playerPrefab == null)
        {
            Debug.LogWarning("SpawnManager: playerPrefab이 할당되지 않았습니다.");
            return;
        }

        Vector3 spawnPos = transform.position;
        Quaternion spawnRot = transform.rotation;

        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            int index = randomSpawn ? Random.Range(0, spawnPoints.Length) : 0;
            Transform targetPoint = spawnPoints[index];

            if (targetPoint != null)
            {
                spawnPos = targetPoint.position;
                spawnRot = targetPoint.rotation;
            }
        }

        Instantiate(playerPrefab, spawnPos, spawnRot);
    }
}    
