using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using System.Collections;

public class Item_Coin : MonoBehaviour
{
    [Header("사운드 설정")]
    [SerializeField] private AudioClip MainSound;
    [Range(0f, 1f)][SerializeField] private float Volume = 1f;

    [Header("스폰 설정")]
    [SerializeField] private GameObject coinPrefab;      // 생성할 Coin 프리팹
    [SerializeField] private BoxCollider2D spawnArea;    // 스폰 경계용 BoxCollider2D

    [Header("랜덤 시간 간격 (초)")]
    [SerializeField] private float minSpawnDelay = 5f;   // 최소 대기 시간
    [SerializeField] private float maxSpawnDelay = 10f;  // 최대 대기 시간

    private AudioSource audioSource;
    public void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        spawnArea = GameObject.Find("Player_Boundry")?.GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<CircleCollider2D>().enabled = false;
            HUDManager.Instance?.SetScore(150);
            Debug.Log("스코어 +150 추가되었습니다");
            audioSource.PlayOneShot(MainSound, Volume);
            Destroy(gameObject, 1f);
        }
    }
    private void OnEnable()
    {
        StartCoroutine(SpawnCoinsRoutine());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator SpawnCoinsRoutine()
    {
        while (true)
        {
            // minSpawnDelay ~ maxSpawnDelay(이상 가능) 사이 무작위 대기
            float waitTime = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(waitTime);

            if (coinPrefab != null && spawnArea != null)
            {
                Vector3 randomPos = GetRandomPointInBounds(spawnArea.bounds);
                Instantiate(coinPrefab, randomPos, Quaternion.identity);
            }
        }
    }

    private Vector3 GetRandomPointInBounds(Bounds bounds)
    {
        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomY = Random.Range(bounds.min.y, bounds.max.y);

        // 2D이므로 Z축은 스포너 기준(또는 0)으로 고정
        return new Vector3(randomX, randomY, transform.position.z);
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnArea == null) return;

        Gizmos.color = new Color(1f, 0.85f, 0f, 0.25f);
        Gizmos.DrawCube(spawnArea.bounds.center, spawnArea.bounds.size);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(spawnArea.bounds.center, spawnArea.bounds.size);
    }
}
