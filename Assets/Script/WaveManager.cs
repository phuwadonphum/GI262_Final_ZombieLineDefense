using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    public int currentWave = 0;
    public int totalZombiesInWave = 5;
    public int zombiesSpawnedSoFar = 0;
    public int activeZombiesCount = 0;
    public float waveCooldownTime = 5f;
    public bool isIntermission = false;

    public GameObject[] zombiePrefabs;
    public Transform[] spawnPoints;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        StartNextWave();
    }

    public void StartNextWave()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        currentWave++;
        zombiesSpawnedSoFar = 0;
        activeZombiesCount = 0;
        isIntermission = false;
        totalZombiesInWave = currentWave * 5;
        StartCoroutine(SpawnWaveRoutine());
    }

    IEnumerator SpawnWaveRoutine()
    {
        while (zombiesSpawnedSoFar < totalZombiesInWave)
        {
            if (GameManager.Instance != null && GameManager.Instance.isGameOver) yield break;

            if (spawnPoints.Length > 0 && zombiePrefabs.Length > 0)
            {
                Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
                GameObject randomZombie = zombiePrefabs[Random.Range(0, zombiePrefabs.Length)];
                Instantiate(randomZombie, sp.position, sp.rotation);
                zombiesSpawnedSoFar++;
                activeZombiesCount++;
            }
            yield return new WaitForSeconds(1.2f);
        }
    }

    public void OnZombieRemoved()
    {
        activeZombiesCount--;
        if (zombiesSpawnedSoFar >= totalZombiesInWave && activeZombiesCount <= 0 && !isIntermission)
        {
            isIntermission = true;
            StartCoroutine(CooldownRoutine());
        }
    }

    IEnumerator CooldownRoutine()
    {
        yield return new WaitForSeconds(waveCooldownTime);
        StartNextWave();
    }
}

