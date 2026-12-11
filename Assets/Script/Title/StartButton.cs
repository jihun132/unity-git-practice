using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
[RequireComponent(typeof(BoxCollider2D))]
public class StartButton : MonoBehaviour
{

    [Tooltip("페이드 인 시작 전 대기 시간(초)")]
    public float waitTime = 1.5f;

    [Tooltip("페이드 인에 걸리는 시간(초)")]
    public float fadeDuration = 1.0f;

    private SpriteRenderer spriteRenderer;
    private float timer = 0f;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Color c = spriteRenderer.color;
        c.a = 0f;
        spriteRenderer.color = c;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer < waitTime)
            return;

        float fadeProgress = Mathf.Clamp01((timer - waitTime) / Mathf.Max(0.0001f, fadeDuration));
        Color c = spriteRenderer.color;
        c.a = fadeProgress;
        spriteRenderer.color = c;
    }

    public UnityEvent onClick;

    void OnMouseDown()
    {
        onClick?.Invoke();
    }

    [Tooltip("전환할 씬 이름")]
    public string targetSceneName = "Game";

    public void LoadGameScene()
    {
        SceneManager.LoadScene(targetSceneName);
    }
}
