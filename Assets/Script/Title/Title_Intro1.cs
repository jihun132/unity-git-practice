using UnityEngine;

public class Title_Intro1 : MonoBehaviour
{
    [Tooltip("초당 증가할 x 크기")]
    public float increaseSpeed = 1.0f;

    public float maxScaleX = 8.55f;

    public void Awake()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Min(scale.x + increaseSpeed * Time.deltaTime, maxScaleX);
        transform.localScale = scale;
    }
}
