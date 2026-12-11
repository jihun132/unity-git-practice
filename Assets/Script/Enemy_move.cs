using UnityEngine;

public class Enemy_move : MonoBehaviour
{
    [Header("이동 범위 콜라이더")]
    public BoxCollider2D moveArea;

    [Header("이동 설정")]
    public float moveSpeed = 3f;
    public float arriveThreshold = 0.15f;
    public float waitTimeAtTarget = 0.5f;
    public float boundaryPadding = 0.25f;
    public float boundaryCheckMargin = 0.05f;

    private Vector3 _targetPos;
    private float _waitTimer;
    private bool _hasTarget;

    private void Start()
    {
        if (moveArea == null)
        {
            Debug.LogError("moveArea(BoxCollider2D)가 할당되지 않았습니다.");
            enabled = false;
            return;
        }
        PickNewTarget();
    }

    private void Update()
    {
        if (!_hasTarget)
        {
            _waitTimer += Time.deltaTime;
            if (_waitTimer >= waitTimeAtTarget)
            {
                _waitTimer = 0f;
                PickNewTarget();
            }
            return;
        }

        Vector3 nextPos = Vector3.MoveTowards(transform.position, _targetPos, moveSpeed * Time.deltaTime);
        transform.position = ClampToBounds(nextPos);

        if (Vector2.Distance(transform.position, _targetPos) <= arriveThreshold || IsTouchingBoundary(transform.position))
        {
            _waitTimer = 0f;
            PickNewTarget();
        }
    }

    private void PickNewTarget()
    {
        Bounds b = moveArea.bounds;
        float padX = Mathf.Min(boundaryPadding, b.extents.x * 0.8f);
        float padY = Mathf.Min(boundaryPadding, b.extents.y * 0.8f);

        Vector3 candidate = _targetPos;
        for (int i = 0; i < 8; i++)
        {
            float x = Random.Range(b.min.x + padX, b.max.x - padX);
            float y = Random.Range(b.min.y + padY, b.max.y - padY);
            candidate = new Vector3(x, y, transform.position.z);

            if (Vector2.Distance(transform.position, candidate) > arriveThreshold * 2f)
                break;
        }

        _targetPos = candidate;
        _hasTarget = true;
    }

    private bool IsTouchingBoundary(Vector3 pos)
    {
        Bounds b = moveArea.bounds;
        bool hitX = pos.x <= b.min.x + boundaryCheckMargin || pos.x >= b.max.x - boundaryCheckMargin;
        bool hitY = pos.y <= b.min.y + boundaryCheckMargin || pos.y >= b.max.y - boundaryCheckMargin;
        return hitX || hitY;
    }

    private Vector3 ClampToBounds(Vector3 pos)
    {
        Bounds b = moveArea.bounds;
        return new Vector3(
            Mathf.Clamp(pos.x, b.min.x, b.max.x),
            Mathf.Clamp(pos.y, b.min.y, b.max.y),
            pos.z
        );
    }
}