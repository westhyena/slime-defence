using UnityEngine;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindObjectOfType<EnemySpawner>()?.Begin();

        // Ensure EventSystem exists for UI interactions
        if (EventSystem.current == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        // Ensure BuildManager exists
        var buildManager = FindObjectOfType<BuildManager>();
        if (buildManager == null)
        {
            var go = new GameObject("BuildManager");
            buildManager = go.AddComponent<BuildManager>();
            buildManager.snapToGrid = true;
            buildManager.gridSize = 1f;
        }

        // Ensure BuildUI exists
        var buildUI = FindObjectOfType<BuildUI>();
        if (buildUI == null)
        {
            var uiGo = new GameObject("BuildUI");
            buildUI = uiGo.AddComponent<BuildUI>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
