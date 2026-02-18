using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;
    
    public BezierPath path;
    public GameObject enemyPrefab; // This prefab must have Enemy script
    
    public int totalWaves = 10;

    [Tooltip("Delay between individual enemy spawns (seconds)")]
    public float spawnDelay = 0.85f; // Increased for a more natural walking flow

    public TMPro.TMP_Text waveText; // UI Text to show current wave
    private int currentWave = 0;

    // Expose current wave to other systems
    public int CurrentWave => currentWave;

    private int enemiesRemainingInWave;
    private bool isSpawning = false;
    
    void Awake() { Instance = this; }

    void Start() { StartCoroutine(SpawnWave()); }

    IEnumerator SpawnWave()
    {
        isSpawning = true;
        currentWave++;
        waveText.text = "Wave: " + currentWave + "/" + totalWaves;

        // Increase enemy count so later waves are crowded even though enemies are slower
        int enemyCount = 30 + (currentWave * currentWave * 2); // heavier per-wave spawn counts
        enemiesRemainingInWave = enemyCount;

        for (int i = 0; i < enemyCount; i++)
        {
            GameObject go = Instantiate(enemyPrefab);
            
            // Logic to swap types based on wave progress
            Enemy.Type type = Enemy.Type.Smidget;
            if (currentWave > 3) type = Enemy.Type.Barbarian;
            if (currentWave > 7) type = Enemy.Type.Supreme;

            go.GetComponent<Enemy>().Initialize(path, type, currentWave);
            
            // Broader delay variation to prevent initial stacking
            float variedDelay = spawnDelay * Random.Range(0.8f, 1.5f);
            
            // Increase the "burst" effect to differentiate groups
            if (i % 6 == 0 && i != 0) variedDelay += 2.0f;

            yield return new WaitForSeconds(variedDelay);
        }

        isSpawning = false; // Finished spawning the group
    }
    public void EnemyDefeated()
{
    enemiesRemainingInWave--;

    // If all enemies are gone and we aren't currently spawning more
    if (enemiesRemainingInWave <= 0 && !isSpawning)
    {
        if (currentWave < totalWaves)
        {
            Debug.Log("Wave Cleared! Get ready for the next one.");
            // Optional: Give a gold bonus for clearing a wave
            GameManager.Instance.AddGold(250); 
            
            // Start the next wave after a 5-second break
            Invoke("StartNextWave", 5f);
        }
        else
        {
            Debug.Log("Victory! All 10 waves cleared.");
            // Trigger your Win UI here
        }
    }
}

void StartNextWave()
{
    StartCoroutine(SpawnWave());
}
}