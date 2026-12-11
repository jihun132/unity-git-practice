using UnityEngine;

public class RocketBullet : MonoBehaviour
{
    [Header("발사 시 사운드 설정")]
    [SerializeField] private AudioClip PlayerShootSound;
    [SerializeField] private float hitVolume = 1f;

    private AudioSource audioSource;

    public void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Start()
    {
        Invoke("DestroySelf", 1.4f);

        audioSource.PlayOneShot(PlayerShootSound, hitVolume);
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
