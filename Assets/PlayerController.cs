using UnityEngine;
using UnityEngine.Audio;

// 플레이어 속성 구현 시스템
public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public GameObject BulletPrefab;
    public float bulletSpeed = 100f;
    private AudioSource audioSource;

    //총알 발사 사운드 속성

    [Header("발사 사운드")]
    [SerializeField] private AudioClip shootClip;
    [Range(0f, 1f)][SerializeField] private float shootVolume = 1f;

    [SerializeField] private Animator animator;
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");

    // 애니메이터 컴포넌트 불러오기
    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    void Update()
    {
        // 이동 조작 구현
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0f);
        transform.position += direction.normalized * speed * Time.deltaTime;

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
