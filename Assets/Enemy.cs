using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Enemy 체력, 속성 구현 스크립트

public class Enemy : MonoBehaviour
{
    // Enemy 기본 체력
    float health = 50.0f;
    // 속도
    public float speed;
    // 체력 보충 코드
    public float Health
    {
        get { return health; }
    }

    // 체력 = 0 사망 코드

    public void TakeDamage(float ratio)
    {
        health -= (int)(health * ratio);
        if (health <= 0)
        {
            Die();
        }
    }
    
    // 사망 시 폭발 애니메이션 후 숨김 처리
    public void Die()
    {
        Destroy(gameObject);
    }

    // Bullet 충돌 시 이벤트
    public void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(10);
            coll.gameObject.SetActive(false);
        }
    }


    [SerializeField] private int maxHp = 100;
    [SerializeField] private int bulletDamage = 25;

    private int currentHp;

    private void Awake()
    {
        currentHp = maxHp;
    }

    //Bullet 충돌 시 사망 애니메이션 구현 코드
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            currentHp -= bulletDamage;

            if (currentHp <= 0)
            {
                GetComponent<Animator>().SetTrigger("DeathBoom");
                Destroy(gameObject, 0.6f);
            }
        }
    }



    // Bullet 연동 관련 (지우지말것)
    public virtual void Move()
    {

    }
}