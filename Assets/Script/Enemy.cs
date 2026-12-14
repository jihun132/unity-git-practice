using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

// Enemy 체력, 속성 구현 스크립트

public class Enemy : MonoBehaviour
{    
    [SerializeField] private int maxHp = 100;

    private AudioSource audioSource;

    private Animator animator;

    [Header("피격 사운드")]
    [SerializeField] private AudioClip HitClip;
    [SerializeField] private AudioClip DeathClip;
    [Range(0f, 1f)][SerializeField] private float hitVolume = 1f;

    [Header("공격 설정")]
    [SerializeField] public GameObject BulletPrefab; // 프리펩 적용
    [SerializeField] public float fireInterval = 0.4f;    // 발사 간격(초)
    [SerializeField] private float bulletSpeed = 8f; // 발사 속도
    [SerializeField] private Transform firePoint;          // 총알 생성 위치(숫자 비워두면 Enemy 위치 사용)

    [Header("아이템 드롭 설정")]
    [SerializeField] private GameObject boomItemPrefab;
    [SerializeField] private GameObject powerItemPrefab;
    [Range(0f, 100f)]
    [SerializeField] private float dropChance = 100f; // 전체 아이템 드롭 확률 (1~100%)
    [Range(0f, 100f)]
    [SerializeField] private float boomRatio = 25f;  // 드롭 시 Boom이 나올 비율 (1~100%) (나머지는 Power)

    // 속도
    public float speed;
    // 체력 보충 코드
    public float Health;

    private EnemySpawn enemySpawn;

    private bool Dead = false;

    public float loop;

    // 사망 시 폭발 애니메이션 후 숨김 처리, HUD 상태 연동
    public void Die()
    {
        if (Dead) return;
        Dead = true;

        DropItem();

        PlayDeathSound();

        if (enemySpawn != null)
        {
            enemySpawn.EnemyDie();
        }

        HUDManager.Instance?.AddKill(1);
        HUDManager.Instance?.SetScore(50);

        Debug.Log("적이 사망하였습니다.");

        GetComponent<Animator>().SetTrigger("DeathBoom");
        Destroy(gameObject, 0.6f);
    }

    // 사망 시 사운드 재생
    private void PlayDeathSound()
    {
        if (DeathClip == null) return;
        Debug.Log("사망 사운드 재생");
        audioSource.PlayOneShot(DeathClip, hitVolume);
    }

    // 데미지 수용 / 체력 = 0 사망 호출
    public void TakeDamage()
    {
        Health -= 25;
        GetComponent<Animator>().SetTrigger("Hit");
        audioSource.PlayOneShot(HitClip, hitVolume);
        if (Health <= 0)
        {
            Die();
        }
    }
    

    // Bullet 충돌 이벤트
    public void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamage();
            Debug.Log("적이 총알에 맞았습니다.");
        }

        if (collision.gameObject.CompareTag("RocketBullet"))
        {
            Die();
            Debug.Log("적이 궁극기에 맞았습니다. 사망");
        }
    }

    private void Awake()
    {
        Health = maxHp;
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        enemySpawn = FindFirstObjectByType<EnemySpawn>();
    }

    //Bullet 충돌 시 빤짝 애니메이션 구현 코드

    // 공격 코드
    public void Update()
    {
        HandleEnemyAttack();
    }

    private float fireTimer;

    private void HandleEnemyAttack()
    {
        if (BulletPrefab == null) return;

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            FireEnemyBullet();
        }
    }

    private void FireEnemyBullet()
    {
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        Quaternion spawnRot = firePoint != null ? firePoint.rotation : transform.rotation;

        GameObject bullet = Instantiate(BulletPrefab, spawnPos, spawnRot);

        // 총알에 Rigidbody2D가 있는 경우(2D 기준): 아래 방향(-transform.up) 또는 발사 포인트 정면으로 발사
        if (bullet.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb2d))
        {
            rb2d.linearVelocity = -transform.up * bulletSpeed; // 필요시 spawnRot * Vector2.up 또는 Vector2.down으로 변경
        }
        // 3D 기준 Rigidbody가 있는 경우
        else if (bullet.TryGetComponent<Rigidbody>(out Rigidbody rb3d))
        {
            rb3d.linearVelocity = spawnRot * Vector3.forward * bulletSpeed;
        }
    }

    private void DropItem() // 사망 시 같은 자리에 아이템 투척
    {
        // 1. 먼저 아이템을 떨어뜨릴지 확률 판정 (예: 50%면 절반 확률로 드롭)
        if (Random.Range(0f, 100f) > dropChance)
            return;

        // 2. Boom과 Power 중 어떤 아이템을 생성할지 결정
        GameObject selectedItem = (Random.Range(0f, 100f) < boomRatio)
            ? boomItemPrefab
            : powerItemPrefab;

        // 3. 적의 현재 위치에 아이템 생성
        if (selectedItem != null)
        {
            Instantiate(selectedItem, transform.position, Quaternion.identity);
        }
    }

    // Bullet 연동 관련 (지우지말것)
    public virtual void Move()
    {

    }
}