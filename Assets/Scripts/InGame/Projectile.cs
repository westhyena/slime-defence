using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Runtime")]
    public Enemy target;
    public float speed = 20f;
    public float damage = 5f;
    public float splashRadius = 0f;
    public float maxLifetime = 5f;
    public bool useSphereVisual = true;

    Vector3 lastKnownTargetPos;
    float life;

    void Start()
    {
        EnsureVisual();
        if (target != null)
        {
            lastKnownTargetPos = target.transform.position;
        }
        else
        {
            lastKnownTargetPos = transform.position + transform.forward * 10f;
        }
    }

    void Update()
    {
        life += Time.deltaTime;
        if (life >= maxLifetime)
        {
            Destroy(gameObject);
            return;
        }

        if (target != null)
        {
            lastKnownTargetPos = target.transform.position;
        }

        Vector3 to = lastKnownTargetPos - transform.position;
        float dist = to.magnitude;
        if (dist <= 0.1f)
        {
            Hit();
            return;
        }

        Vector3 dir = to.normalized;
        transform.position += dir * speed * Time.deltaTime;
        if (dir != Vector3.zero)
        {
            transform.forward = dir;
        }
    }

    void Hit()
    {
        if (splashRadius > 0.05f)
        {
            foreach (var enemy in Enemy.All)
            {
                if (enemy == null) continue;
                float d = (enemy.transform.position - transform.position).magnitude;
                if (d <= splashRadius)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }
        else
        {
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }

    void EnsureVisual()
    {
        var hasRenderer = GetComponentInChildren<MeshRenderer>() != null;
        if (hasRenderer) return;

        PrimitiveType primitive = useSphereVisual ? PrimitiveType.Sphere : PrimitiveType.Cube;
        GameObject visual = GameObject.CreatePrimitive(primitive);
        visual.name = "ProjectileVisual";
        visual.transform.SetParent(transform, false);
        visual.transform.localScale = Vector3.one * 0.2f;

        var col = visual.GetComponent<Collider>();
        if (col != null) Destroy(col);
    }

    void OnDrawGizmosSelected()
    {
        if (splashRadius > 0.05f)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, splashRadius);
        }
    }
}


