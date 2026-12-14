using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SmoothFadeOutOnStart : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 1.5f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        Color startColor = spriteRenderer.color;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / fadeDuration);

            Color nextColor = startColor;
            nextColor.a = Mathf.Lerp(startColor.a, 0f, normalizedTime);
            spriteRenderer.color = nextColor;

            yield return null;
        }

        Color finalColor = spriteRenderer.color;
        finalColor.a = 0f;
        spriteRenderer.color = finalColor;
    }
}
