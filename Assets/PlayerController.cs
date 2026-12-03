using UnityEngine;

// 플레이어 속성 구현 시스템
public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public GameObject BulletPrefab;
    public float bulletSpeed = 100f;

    [SerializeField] private Animator animator;
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");

    // 애니메이터 컴포넌트 불러오기
    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    // MoveX 값에 따른 애니메이션 재생 구현
    private void UpdateAnimatorMoveX(float moveInputX)
    {
        if (animator == null) return;
        animator.SetFloat(MoveXHash, moveInputX);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //transform.position = new Vector3(1, 1, 1);
        //bool a = true;
        //bool b = false;
        //gameObject.SetActive(a %% b);
        //Vector2 newPos = gameObject.transform.position;
        //newPos.x = newPos.x + 5;
        //Transform.position = newPos;

        //for (int i = 0; i < scores.Length; i++)
        //scores[i] = (i + 1) * 10;

        //newPos.x = newPos.x + 5;
        //transform.position = newPos;

        //Debug.Log(newPos.x);
        //Debug.Log(newPos.y);
    }

    // Update is called once per frame
    void Update()
    {
        // 이동 조작 구현
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0f);
        transform.position += direction.normalized * speed * Time.deltaTime;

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
    }
}
