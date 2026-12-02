using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    float health = 50.0f;
    public float speed;
    public float Health
    {
        get { return health; }
    }

    void TakeDamage(int value)
    {
        health -= value;
        if (health <= 0)
        {
            Die();
        }
    }

    public void TakeDamage(float ratio)
    {
        health -= (int)(health * ratio);
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(this.gameObject);
    }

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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            currentHp -= bulletDamage;

            if (currentHp <= 0)
            {
                currentHp = 0;
                Destroy(gameObject);
            }
        }
    }

    [SerializeField] private AudioClip hitSfx;
    [SerializeField] private AudioClip deathSfx;

    private void PlaySfx(AudioClip clip)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, transform.position);
        }
    }

    public virtual void Move()
    {

    }
}