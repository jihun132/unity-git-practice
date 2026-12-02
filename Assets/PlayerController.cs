using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public GameObject BulletPrefab;
    public float bulletSpeed = 100f;
    public Animator animator;

    void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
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
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0f);
        transform.position += direction.normalized * speed * Time.deltaTime;

        int moveDir = 0;
        if (x > 0.01f)
        {
            moveDir = 1;
        }
        else if (x < -0.01f)
        {
            moveDir = -1;
        }

        if (animator != null)
        {
            animator.SetInteger("MoveDir", moveDir);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            for(int i = 0; i < 3; i++)
            {
                GameObject Bullet = Instantiate(BulletPrefab);
                Vector3 bulletPos = transform.position;
                bulletPos.y += 0.3f * i;
                Bullet.transform.position = bulletPos;
                Bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up * bulletSpeed);
            }
        }
    }
}
