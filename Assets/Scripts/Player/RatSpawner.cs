
using UnityEngine;

public class RatSpawner : MonoBehaviour
{
    [Header("Spawner")]
    [SerializeField] private GameObject prefab;
    [SerializeField] private Transform spawnPoint;

    [Header("Time")]
    [SerializeField] private float minTime = 2f;
    [SerializeField] private float maxTime = 5f;

    private float timer;

    private void Start()
    {
        GenerateRandomTime();
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);

            GenerateRandomTime();
        }
    }

    private void GenerateRandomTime()
    {
        timer = Random.Range(minTime, maxTime);
    }
}
