using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    public static readonly HashSet<Tower> All = new HashSet<Tower>();
    [Header("Config")]
    public TowerType towerType = TowerType.Rapid;
    public bool useSphereVisual = true;
    public Transform shootPoint;

    [Header("Stats")]
    public TowerStats stats;

    [Header("Targeting")]
    public float acquireInterval = 0.2f;
    public LayerMask enemyLayerMask = ~0;

    float lastShotTime = -999f;
    float lastAcquireTime = -999f;
    Enemy currentTarget;

    void Awake()
    {
        if (stats == null)
        {
            stats = TowerStats.CreateDefaults(towerType);
        }
        EnsureVisual();
        if (shootPoint == null)
        {
            var sp = new GameObject("ShootPoint");
            sp.transform.SetParent(transform, false);
            sp.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            shootPoint = sp.transform;
        }
    }

    void OnEnable()
    {
        All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
    }

    void Update()
    {
        TryAcquireTarget();
        TryShoot();
    }

    void TryAcquireTarget()
    {
        if (Time.time - lastAcquireTime < acquireInterval) return;
        lastAcquireTime = Time.time;

        Enemy best = null;
        float bestSqr = float.MaxValue;
        float rangeSqr = stats.range * stats.range;

        foreach (var enemy in Enemy.All)
        {
            if (enemy == null) continue;
            float sqr = (enemy.transform.position - transform.position).sqrMagnitude;
            if (sqr <= rangeSqr && sqr < bestSqr)
            {
                bestSqr = sqr;
                best = enemy;
            }
        }

        currentTarget = best;
    }

    void TryShoot()
    {
        if (currentTarget == null) return;
        float cd = 1f / Mathf.Max(0.0001f, stats.fireRatePerSecond);
        if (Time.time - lastShotTime < cd) return;

        lastShotTime = Time.time;
        FireAt(currentTarget);
    }

    void FireAt(Enemy target)
    {
        GameObject go = new GameObject("Projectile");
        go.transform.position = shootPoint.position;
        go.transform.rotation = Quaternion.LookRotation((target.transform.position - shootPoint.position).normalized, Vector3.up);

        var proj = go.AddComponent<Projectile>();
        proj.target = target;
        proj.speed = stats.projectileSpeed;
        proj.damage = stats.damage;
        proj.splashRadius = stats.splashRadius;
        proj.useSphereVisual = towerType != TowerType.Heavy;
    }

    void EnsureVisual()
    {
        var hasRenderer = GetComponentInChildren<MeshRenderer>() != null;
        if (hasRenderer) return;

        PrimitiveType primitive = useSphereVisual ? PrimitiveType.Sphere : PrimitiveType.Cube;
        GameObject visual = GameObject.CreatePrimitive(primitive);
        visual.name = "TowerVisual";
        visual.transform.SetParent(transform, false);
        visual.transform.localScale = Vector3.one * 1.2f;

        var col = visual.GetComponent<Collider>();
        if (col != null) Destroy(col);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, stats != null ? stats.range : TowerStats.CreateDefaults(towerType).range);
    }
}


