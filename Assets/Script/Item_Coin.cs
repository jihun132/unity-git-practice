using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class Item_Coin : MonoBehaviour
{
    [Header("사운드 설정")]
    [SerializeField] private AudioClip MainSound;
    [Range(0f, 1f)][SerializeField] private float Volume = 1f;

    private AudioSource audioSource;
    public void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<CircleCollider2D>().enabled = false;
            HUDManager.Instance?.SetScore(150);
            Debug.Log("스코어 +150 추가되었습니다");
            audioSource.PlayOneShot(MainSound, Volume);
            Destroy(gameObject, 1f);
        }
    }
}
