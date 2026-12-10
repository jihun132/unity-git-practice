using UnityEngine;

public class Enemy_movet : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float moveChangeInterval = 1.5f;
    [SerializeField] private Vector2 minBounds = new Vector2(-8f, -4f);
    [SerializeField] private Vector2 maxBounds = new Vector2(8f, 4f);

    [Header("Shooting")]
    [SerializeField] private GameObject EnemybulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 1.2f;
    [SerializeField] private float bulletSpeed = 8f;

    private Vector2 moveDirection;
    private float moveTimer;
    private float fireTimer;

    private void Start()
    {
        PickRandomDirection();
    }

    private void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    private void HandleMovement()
    {
        moveTimer -= Time.deltaTime;
        if (moveTimer <= 0f)
        {
            PickRandomDirection();
            moveTimer = moveChangeInterval;
        }

        Vector3 nextPos = transform.position + (Vector3)(moveDirection * moveSpeed * Time.deltaTime);

        // 맵 경계에 닿으면 반대 방향으로 전환
        if (nextPos.x < minBounds.x || nextPos.x > maxBounds.x)
        {
            moveDirection.x *= -1f;
            nextPos.x = Mathf.Clamp(nextPos.x, minBounds.x, maxBounds.x);
        }

        if (nextPos.y < minBounds.y || nextPos.y > maxBounds.y)
        {
            moveDirection.y *= -1f;
            nextPos.y = Mathf.Clamp(nextPos.y, minBounds.y, maxBounds.y);
        }

        transform.position = nextPos;
    }

    private void PickRandomDirection()
    {
        Vector2 dir = Random.insideUnitCircle;
        moveDirection = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector2.left;
    }

    private void HandleShooting()
    {
        if (EnemybulletPrefab == null) return;

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireInterval;
        }
    }

    private void Shoot()
    {
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject bullet = Instantiate(EnemybulletPrefab, spawnPos, Quaternion.identity);

        // 총알에 Rigidbody2D가 있다면 현재 이동 방향 또는 아래/플레이어 방향으로 발사
        if (bullet.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            Vector2 shootDir = moveDirection.sqrMagnitude > 0.001f ? moveDirection : Vector2.down;
            rb.linearVelocity = shootDir * bulletSpeed;
        }
    }
}