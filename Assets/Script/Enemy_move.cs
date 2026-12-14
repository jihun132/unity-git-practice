using UnityEngine;

public class Enemy_Move : MonoBehaviour
{
    private enum State
    {
        Entering, // 맵 안으로 내려오는 중
        Roaming   // 범위 내 자유 이동 중
    }

    [Header("진입 설정")]
    [SerializeField] private float entrySpeed = 4f;
    [SerializeField] private float entryTargetY = 2f; // 이 Y좌표에 도달하면 자유 이동 시작

    [Header("자유 이동 설정")]
    [SerializeField] private BoxCollider2D moveBounds; // 이동 가능 범위 콜라이더
    [SerializeField] private float roamSpeed = 2.5f;
    [SerializeField] private float minWaitTime = 0.5f;
    [SerializeField] private float maxWaitTime = 1.8f;

    private State currentState = State.Entering;
    private Vector2 currentTargetPos;
    private float waitTimer;

    public void Start()
    {
        moveBounds = GameObject.Find("Enemy_Boundry")?.GetComponent<BoxCollider2D>();
    }

    // 스포너에서 생성 시 범위와 목표 높이를 주입할 때 사용
    public void Initialize(BoxCollider2D bounds, float targetY)
    {
        moveBounds = bounds;
        entryTargetY = targetY;
        currentState = State.Entering;
    }

    private void Update()
    {
        switch (currentState)
        {
            case State.Entering:
                HandleEntering();
                break;

            case State.Roaming:
                HandleRoaming();
                break;
        }
    }

    private void HandleEntering()
    {
        // 현재 위치에서 아래쪽(entryTargetY)으로 이동
        Vector3 targetPos = new Vector3(transform.position.x, entryTargetY, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPos, entrySpeed * Time.deltaTime);

        // 목표 높이에 도달했거나 그보다 아래로 내려왔다면 자유 이동으로 전환
        if (transform.position.y <= entryTargetY)
        {
            transform.position = targetPos;
            currentState = State.Roaming;
            if (moveBounds != null)
            {
                PickNextTargetInBounds();
            }
        }
    }

    private void HandleRoaming()
    {
        if (moveBounds == null) return;

        // 목표 지점에 도달했는지 확인
        if (Vector2.Distance(transform.position, currentTargetPos) <= 0.05f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                PickNextTargetInBounds();
            }
            return;
        }

        // BoxCollider2D 범위 내부로 클램프된 목표 지점을 향해 이동
        Vector2 clampedTarget = ClampToBounds(currentTargetPos);
        Vector2 nextPos = Vector2.MoveTowards(transform.position, clampedTarget, roamSpeed * Time.deltaTime);
        transform.position = new Vector3(nextPos.x, nextPos.y, transform.position.z);
    }

    private void PickNextTargetInBounds()
    {
        Bounds bounds = moveBounds.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomY = Random.Range(bounds.min.y, bounds.max.y);

        currentTargetPos = new Vector2(randomX, randomY);
        waitTimer = Random.Range(minWaitTime, maxWaitTime);
    }

    private Vector2 ClampToBounds(Vector2 pos)
    {
        Bounds bounds = moveBounds.bounds;
        float clampedX = Mathf.Clamp(pos.x, bounds.min.x, bounds.max.x);
        float clampedY = Mathf.Clamp(pos.y, bounds.min.y, bounds.max.y);
        return new Vector2(clampedX, clampedY);
    }

    // 에디터에서 현재 목표 지점을 시각적으로 확인
    private void OnDrawGizmosSelected()
    {
        if (currentState == State.Roaming)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(currentTargetPos, 0.2f);
        }
    }
}