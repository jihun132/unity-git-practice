using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class Title_Text : MonoBehaviour
{
    [Tooltip("나타나기 전 대기 시간(초)")]
    public float waitTime = 2.8f;

    [Tooltip("페이드 인 시간(초)")]
    public float fadeDuration = 0.35f;

    private CanvasGroup canvasGroup;
    private float timer = 0f;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer < waitTime)
            return;

        float t = Mathf.Clamp01((timer - waitTime) / Mathf.Max(0.0001f, fadeDuration));
        canvasGroup.alpha = t;
    }
}
