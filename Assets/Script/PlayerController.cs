using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

// 플레이어 속성 구현 시스템
public class PlayerController : MonoBehaviour
{
    [Header("플레이어 기본 속성")]
    [SerializeField] private int maxHp = 100;
    public float speed = 10f;
    public GameObject BulletPrefab;
    public GameObject RocketBulletPrefab;
    public float bulletSpeed = 100f;
    [SerializeField] private BoxCollider2D playerBoundary;

    [Header("사운드 설정")]
    [SerializeField] private AudioClip Hit;
    [SerializeField] private AudioClip DeathBoom;
    [Range(0f, 1f)][SerializeField] private float Volume = 1f;
    private AudioSource audioSource;

    public int Health; //체력

    public int value;

    public int Special; //궁극기 (Boom)

    private bool Dead = false; // 사망 유무

    [SerializeField] private Animator animator;
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");

    // 총알 맞으면 사운드 재생
    private void PlayHitSound()
    {
        if (Hit == null) return;
        Debug.Log("플레이어 피격 사운드 재생");
        // 적이 즉시 파괴되지 않는 구조라면 위 줄 대신 아래 줄 사용 가능
        audioSource.PlayOneShot(Hit, Volume);
    }

    //죽으면 재생
    private void PlayDeathSound()
    {
        if (DeathBoom == null) return;
        Debug.Log("플레이어 사망 사운드 재생");
        // 적이 즉시 파괴되지 않는 구조라면 위 줄 대신 아래 줄 사용 가능
        audioSource.PlayOneShot(DeathBoom, Volume);
    }

    // 애니메이터, 맵 경계 컴포넌트 불러오기
    private void Awake()
    {
        playerBoundary = GameObject.Find("Player_Boundry")?.GetComponent<BoxCollider2D>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }    
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        HUDManager.Instance?.SetHealth(Health, maxHp);
        HUDManager.Instance?.AddKill(0);

        Health = maxHp;
    }

    // MoveX 값에 따른 애니메이션 재생 구현
    private void UpdateAnimatorMoveX(float moveInputX)
    {
        if (animator == null) return;
        animator.SetFloat(MoveXHash, moveInputX);
    }

    //EnemyBullet 충돌 시 피격 애니메이션 구현 코드
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            other.gameObject.SetActive(false);
            value = 10;
            TakeDamage();
            PlayHitSound();
            GetComponent<Animator>().SetTrigger("Hit");
            Debug.Log("플레이어가 총알에 맞았습니다!");
        }
        if (other.CompareTag("Item_Power"))
        {
            Debug.Log("맛있다");
            Health += 20;
            HUDManager.Instance?.SetHealth(Health, maxHp);
        }
        if (other.CompareTag("Item_Boom"))
        {
            Debug.Log("궁극기 획득, E키를 눌러 로켓을 발사하세요");
            Special += 1;
            HUDManager.Instance?.SetSpecial(Special);
        }
    }

    // 데미지 수용/체력 = 0 사망 호출
    public void TakeDamage()
    {
        Health -= value;
        if (Health <= 0)
        {
            Die();
        }
        // HUD 연동
        HUDManager.Instance?.SetHealth(Health, maxHp);
    }

    // 사망 시 폭발 애니메이션 후 숨김 처리
    public void Die()
    {
        if (Dead) return;
        Dead = true;
        GetComponent<CircleCollider2D>().enabled = false;
        Debug.Log("플레이어가 사망하였습니다!!");

        if (Death_Screen.Instance != null)
        {
            Death_Screen.Instance.Show();
        }
        else
        {
            Debug.LogWarning("Death_Screen 스크립트가 지워졌거나 손상되었습니다.");
        }

        PlayDeathSound();
        GetComponent<Animator>().SetTrigger("DeathBoom");
        Destroy(gameObject, 1f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // HUD 연동
        Health = maxHp;
        HUDManager.Instance?.SetHealth(Health, maxHp);
    }
    void Update()
    {
        // 이동 조작 구현
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0f);
        transform.position += direction.normalized * speed * Time.deltaTime;

        //공격 코드
        if (Input.GetKeyDown(KeyCode.Space))
        {
            for(int i = 0; i < 1; i++)
            {
                GameObject Bullet = Instantiate(BulletPrefab);
                Vector3 bulletPos = transform.position;
                bulletPos.y += 0.3f * i;
                Bullet.transform.position = bulletPos;
                Bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up * bulletSpeed);
            }
        }

        // 애니메이션 - 키 상호작용
        float moveX = Input.GetAxisRaw("Horizontal"); // 왼쪽 -1, 정지 0, 오른쪽 1
        UpdateAnimatorMoveX(moveX);

        // 궁극기 발사 키
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Special <= 0)
                return;
            Special -= 1;
            for (int i = 0; i < 1; i++)
            {
                GameObject RocketBullet = Instantiate(RocketBulletPrefab);
                Vector3 rocketbulletPos = transform.position;
                rocketbulletPos.y += 0.3f * i;
                RocketBullet.transform.position = rocketbulletPos;
                RocketBullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up * bulletSpeed);
            }
            HUDManager.Instance?.SetSpecial(Special);
        }

        if (playerBoundary == null) return;

        Bounds b = playerBoundary.bounds;
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, b.min.x, b.max.x);
        pos.y = Mathf.Clamp(pos.y, b.min.y, b.max.y);

        transform.position = pos;
    }
}
