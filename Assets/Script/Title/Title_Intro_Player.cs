using UnityEngine;
using UnityEngine.UIElements;

public class Title_Intro_Player : MonoBehaviour
{
    public float waitTime = 2.0f;
    private float elapsedTime = 0f;
    [Tooltip("초당 증가할 y값 속도")]
    public float increaseSpeed = 0.5f;

    public float maxPositionY = 2.86f;

    void Update()
    {
        elapsedTime += Time.deltaTime;

        // 대기 시간이 지나기 전에는 아무것도 하지 않음
        if (elapsedTime < waitTime)
            return;

        Vector3 position = transform.localPosition;
        float nextY = Mathf.Min(position.y + increaseSpeed * Time.deltaTime, maxPositionY);

        position.y = nextY;
        transform.localPosition = position;
    }
}
