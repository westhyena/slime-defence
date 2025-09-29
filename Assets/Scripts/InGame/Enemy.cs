using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static readonly HashSet<Enemy> All = new HashSet<Enemy>();

    [Header("Kind & Visual")]
    public EnemyKind kind = EnemyKind.Normal1;
    public bool useSphereVisual = true;

    [Header("Stats (auto from kind if <= 0)")]
    public float maxHealth = 0f;
    public float moveSpeed = 0f;

    [Header("Runtime")]
    public float currentHealth = 0f;
    public Vector3[] pathPoints;
    public int currentPathIndex = 0;
    public float waypointTolerance = 0.05f;

    void OnEnable()
    {
        All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
    }

    void Awake()
    {
        if (maxHealth <= 0f || moveSpeed <= 0f)
        {
            float hp, speed;
            EnemyBalance.GetStats(kind, out hp, out speed);
            maxHealth = hp;
            moveSpeed = speed;
        }
        currentHealth = maxHealth;
        EnsureVisual();
    }

    void Update()
    {
        AdvanceAlongPath();
    }

    public void Initialize(EnemyKind initKind, Vector3[] path)
    {
        kind = initKind;
        float hp, speed;
        EnemyBalance.GetStats(kind, out hp, out speed);
        maxHealth = hp;
        moveSpeed = speed;
        currentHealth = maxHealth;
        pathPoints = path;
        currentPathIndex = 0;
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0f) return;
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

    void AdvanceAlongPath()
    {
        if (pathPoints == null || pathPoints.Length == 0)
        {
            return;
        }

        Vector3 target = pathPoints[currentPathIndex];
        Vector3 toTarget = target - transform.position;
        float dist = toTarget.magnitude;
        if (dist <= waypointTolerance)
        {
            currentPathIndex++;
            if (currentPathIndex >= pathPoints.Length)
            {
                Destroy(gameObject);
                return;
            }
            target = pathPoints[currentPathIndex];
            toTarget = target - transform.position;
        }

        if (toTarget.sqrMagnitude > 0.0001f)
        {
            Vector3 dir = toTarget.normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
            if (dir != Vector3.zero)
            {
                transform.forward = dir;
            }
        }
    }

    void EnsureVisual()
    {
        var hasRenderer = GetComponentInChildren<MeshRenderer>() != null;
        if (hasRenderer) return;

        PrimitiveType primitive = useSphereVisual ? PrimitiveType.Sphere : PrimitiveType.Cube;
        GameObject visual = GameObject.CreatePrimitive(primitive);
        visual.name = "EnemyVisual";
        visual.transform.SetParent(transform, false);
        visual.transform.localScale = Vector3.one * 0.9f;

        var col = visual.GetComponent<Collider>();
        if (col != null) Destroy(col);
    }

    void OnDrawGizmosSelected()
    {
        if (pathPoints == null || pathPoints.Length == 0) return;
        Gizmos.color = Color.yellow;
        Vector3 prev = transform.position;
        for (int i = 0; i < pathPoints.Length; i++)
        {
            Gizmos.DrawWireSphere(pathPoints[i], 0.1f);
            if (i == 0)
            {
                Gizmos.DrawLine(transform.position, pathPoints[i]);
            }
            else
            {
                Gizmos.DrawLine(pathPoints[i - 1], pathPoints[i]);
            }
        }
    }
}


