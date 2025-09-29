using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn")]
    public Transform spawnPoint;
    public float spawnInterval = 1.0f;
    public int maxAlive = 50;

    [Header("Path")] 
    public Transform[] pathWaypoints;

    [Header("Visual")] 
    public bool enemiesUseSphereVisual = true;

    Coroutine spawnRoutine;

    public void Begin()
    {
        if (spawnRoutine == null)
        {
            spawnRoutine = StartCoroutine(SpawnLoop());
        }
    }

    public void StopSpawning()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    IEnumerator SpawnLoop()
    {
        var kinds = new EnemyKind[]
        {
            EnemyKind.Fast1, EnemyKind.Fast2, EnemyKind.Fast3,
            EnemyKind.Tank1, EnemyKind.Tank2, EnemyKind.Tank3,
            EnemyKind.Normal1, EnemyKind.Normal2, EnemyKind.Normal3,
        };

        WaitForSeconds wait = new WaitForSeconds(spawnInterval);
        while (true)
        {
            // respect maxAlive
            if (Enemy.All.Count < maxAlive)
            {
                EnemyKind kind = kinds[Random.Range(0, kinds.Length)];
                Spawn(kind);
            }

            yield return wait;
        }
    }

    public void Spawn(EnemyKind kind)
    {
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        GameObject go = new GameObject("Enemy_" + kind.ToString());
        go.transform.position = pos;
        var enemy = go.AddComponent<Enemy>();
        enemy.useSphereVisual = enemiesUseSphereVisual;
        enemy.Initialize(kind, BuildPath());
    }

    Vector3[] BuildPath()
    {
        if (pathWaypoints == null || pathWaypoints.Length == 0)
        {
            // fallback: straight line ahead
            Vector3 start = spawnPoint != null ? spawnPoint.position : transform.position;
            return new Vector3[]
            {
                start + new Vector3(4f, 0f, 0f),
                start + new Vector3(8f, 0f, 0f),
                start + new Vector3(12f, 0f, 0f),
            };
        }

        List<Vector3> points = new List<Vector3>(pathWaypoints.Length);
        for (int i = 0; i < pathWaypoints.Length; i++)
        {
            if (pathWaypoints[i] != null)
            {
                points.Add(pathWaypoints[i].position);
            }
        }
        return points.ToArray();
    }
}


