using UnityEngine;

public enum TowerType
{
    Rapid,
    Splash,
    Heavy
}

public enum EnemyKind
{
    Fast1,
    Fast2,
    Fast3,
    Tank1,
    Tank2,
    Tank3,
    Normal1,
    Normal2,
    Normal3
}

[System.Serializable]
public class TowerStats
{
    public float damage;
    public float fireRatePerSecond;
    public float range;
    public float projectileSpeed;
    public float splashRadius;

    public static TowerStats CreateDefaults(TowerType type)
    {
        var stats = new TowerStats();
        switch (type)
        {
            case TowerType.Rapid:
                stats.damage = 5f;
                stats.fireRatePerSecond = 3.5f;
                stats.range = 7f;
                stats.projectileSpeed = 18f;
                stats.splashRadius = 0f;
                break;
            case TowerType.Splash:
                stats.damage = 8f;
                stats.fireRatePerSecond = 1.2f;
                stats.range = 6.5f;
                stats.projectileSpeed = 16f;
                stats.splashRadius = 2.5f;
                break;
            case TowerType.Heavy:
                stats.damage = 20f;
                stats.fireRatePerSecond = 0.6f;
                stats.range = 8.5f;
                stats.projectileSpeed = 22f;
                stats.splashRadius = 0f;
                break;
        }
        return stats;
    }
}

public static class EnemyBalance
{
    public static void GetStats(EnemyKind kind, out float maxHealth, out float moveSpeed)
    {
        switch (kind)
        {
            case EnemyKind.Fast1: maxHealth = 20f; moveSpeed = 3.0f; break;
            case EnemyKind.Fast2: maxHealth = 28f; moveSpeed = 3.6f; break;
            case EnemyKind.Fast3: maxHealth = 36f; moveSpeed = 4.2f; break;

            case EnemyKind.Tank1: maxHealth = 70f; moveSpeed = 1.4f; break;
            case EnemyKind.Tank2: maxHealth = 90f; moveSpeed = 1.3f; break;
            case EnemyKind.Tank3: maxHealth = 120f; moveSpeed = 1.2f; break;

            case EnemyKind.Normal1: maxHealth = 35f; moveSpeed = 2.0f; break;
            case EnemyKind.Normal2: maxHealth = 45f; moveSpeed = 2.2f; break;
            case EnemyKind.Normal3: maxHealth = 55f; moveSpeed = 2.4f; break;

            default: maxHealth = 40f; moveSpeed = 2.2f; break;
        }
    }
}


