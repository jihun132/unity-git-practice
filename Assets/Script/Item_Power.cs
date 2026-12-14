using UnityEngine;
using UnityEngine.Audio;
using static UnityEngine.Rendering.DebugUI;

public class Item_Power : MonoBehaviour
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

    //Player 충돌 시 체력 지급
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("플레이어의 체력을 +20 보충하였습니다");
            audioSource.PlayOneShot(MainSound, Volume);
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<BoxCollider2D>().enabled = false;
            Destroy(gameObject, 1f);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
