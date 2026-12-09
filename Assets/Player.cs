using UnityEngine;

// 플레이어 체력/자원 시스템
public class Player : MonoBehaviour
{
    [SerializeField] private int maxHp = 100;

    private int health;
    private int damage;

    // 체력 = 0 사망 코드
    public void TakeDamage(int value)
    {
        health -= value;
        if (health <= 0)
            {
                Die();
            }
        // HUD 연동
        health -= damage;
        HUDManager.Instance?.SetHealth(health, maxHp);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // HUD 연동
        health = maxHp;
        HUDManager.Instance?.SetHealth(health, maxHp);
    }

    // 사망 시 숨김 처리
    void Die()
    {
        Destroy(this.gameObject);
    }

    // 적과 부딫히면 상대방에게 데미지 20 전송
    public void OnCollisionEnter2D(Collision2D collision)
    {
        //TakeDamage(20);
        //Destroy(collision.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
