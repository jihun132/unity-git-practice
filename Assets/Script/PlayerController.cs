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
    public float bulletSpeed = 100f;

    [Header("피격 사운드")]
    [SerializeField] private AudioClip hitClip;
    [Range(0f, 1f)][SerializeField] private float hitVolume = 1f;
    private AudioSource audioSource;

    public int Health;

    public int value;

    private bool Dead = false;

    //총알 발사 사운드 속성

    [Header("발사 사운드")]
    [SerializeField] private AudioClip shootClip;
    [Range(0f, 1f)][SerializeField] private float shootVolume = 1f;

    [SerializeField] private Animator animator;
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");

    // 총알 맞으면 사망 사운드 재생
    private void PlayDeathSound()
    {
        if (hitClip == null) return;
        Debug.Log("플레이어 피격 사운드 재생");
        // 적이 즉시 파괴되지 않는 구조라면 위 줄 대신 아래 줄 사용 가능
        audioSource.PlayOneShot(hitClip, hitVolume);
    }

    // 애니메이터 컴포넌트 불러오기
    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
            
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        HUDManager.Instance?.SetHealth(Health, maxHp);

        Health = maxHp;
    }

    // MoveX 값에 따른 애니메이션 재생 구현
    private void UpdateAnimatorMoveX(float moveInputX)
    {
        if (animator == null) return;
        animator.SetFloat(MoveXHash, moveInputX);
    }

    // 총알 발사 사운드 재생
    private void PlayShootSound()
    {
        Debug.Log("피격 사운드 재생");
        if (shootClip != null)
        {
            audioSource.PlayOneShot(shootClip, shootVolume);
        }
    }

    //EnemyBullet 충돌 시 사망 애니메이션 구현 코드
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            other.gameObject.SetActive(false);
            value = 10;
            TakeDamage();
            GetComponent<Animator>().SetTrigger("Hit");
            Debug.Log("플레이어가 총알에 맞았습니다!");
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

        Debug.Log("플레이어가 사망하였습니다!!");

        GetComponent<Animator>().SetTrigger("DeathBoom");
        Destroy(gameObject, 0.6f);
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
            PlayShootSound();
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


    }
}
