using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Enemy 체력, 속성 구현 스크립트

public class Enemy : MonoBehaviour
{    
    [SerializeField] private int maxHp = 100;

    private AudioSource audioSource;

    private Animator animator;

    [Header("피격 사운드")]
    [SerializeField] private AudioClip hitClip;
    [Range(0f, 1f)][SerializeField] private float hitVolume = 1f;

    float health;
    // 속도
    public float speed;
    // 체력 보충 코드
    public float Health
    {
        get { return health; }
    }
    private bool isDead = false;

    
    // 사망 시 폭발 애니메이션 후 숨김 처리, HUD 상태 연동
    public void Die()
    {
        if (isDead) return;
        isDead = true;

        HUDManager.Instance?.AddKill(1);

        Debug.Log("적이 사망하였습니다.");

        GetComponent<Animator>().SetTrigger("DeathBoom");
        Destroy(gameObject, 0.6f);
    }

    // 피격 시 사운드 재생
    private void PlayHitSound()
    {
        if (hitClip == null) return;
        Debug.Log("피격 사운드 재생");
        // 적이 즉시 파괴되지 않는 구조라면 위 줄 대신 아래 줄 사용 가능
        audioSource.PlayOneShot(hitClip, hitVolume);
    }

    // 체력 = 0 사망 코드
    public void TakeDamage()
    {
        health -= 25;
        if (health <= 0)
        {
            Die();
            PlayHitSound();
        }
    }
    

    // Bullet 충돌 시 이벤트
    public void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Bullet"))
        {
            TakeDamage();
            coll.gameObject.SetActive(false);
        }
    }

    private void Awake()
    {
        health = maxHp;
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

    }

    //Bullet 충돌 시 사망 애니메이션 구현 코드
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage();
            GetComponent<Animator>().SetTrigger("Hit");
        }
    }

    // Bullet 연동 관련 (지우지말것)
    public virtual void Move()
    {

    }
}