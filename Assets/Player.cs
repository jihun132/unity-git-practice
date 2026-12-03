using UnityEngine;

// 플레이어 체력/자원 시스템
public class Player : MonoBehaviour
{
    // 기본 체력
    float health = 100.0f;

    // 체력 = 0 사망 코드
    void TakeDamage(int value)
    {
        health -= value;
        if (health <= 0)
            {
                Die();
            }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
