using UnityEngine;

public class Item_Boom : MonoBehaviour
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

    //Player 충돌 시 아이템 지급
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("궁극기를 지급하였습니다");
            audioSource.PlayOneShot(MainSound, Volume);
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<BoxCollider2D>().enabled = false;
            Destroy(gameObject, 1f);
        }
    }
}
