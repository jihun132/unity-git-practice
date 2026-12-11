using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    void Start()
    {
        Invoke("DestroySelf", 1.4f);
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }

    private bool isDestroyed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDestroyed) return;

        if (other.CompareTag("Player"))
        {
            isDestroyed = true;
            Destroy(gameObject);
        }
    }
}
