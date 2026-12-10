using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private bool spawnOnStart = true;

    private GameObject currentPlayer;

    private void Start()
    {
        if (spawnOnStart)
        {
            SpawnPlayer();
        }
    }

    public void SpawnPlayer()
    {
        if (playerPrefab == null)
        {
            Debug.LogWarning("SpawnManager: playerPrefab이 연결되지 않았습니다.");
            return;
        }

        currentPlayer = Instantiate(playerPrefab, transform.position, transform.rotation);
    }
}