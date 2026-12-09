using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] public int bulletDamage = 25;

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

        if (other.CompareTag("Enemy"))
        {
            isDestroyed = true;
            Destroy(gameObject);
        }
    }
}