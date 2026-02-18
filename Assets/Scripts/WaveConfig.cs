using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "TowerDefense/WaveConfig", fileName = "WaveConfig")]
public class WaveConfig : ScriptableObject
{
    [System.Serializable]
    public class SubWave
    {
        public Enemy.Type enemyType = Enemy.Type.Smidget;
        public int count = 10;
        [Tooltip("Delay between each enemy in this subwave (seconds)")]
        public float spawnDelay = 0.35f;
        [Tooltip("Max +/- jitter applied to spawnDelay (seconds)")]
        public float spawnJitter = 0.05f;
        [Tooltip("Delay before this subwave starts (after previous subwave)")]
        public float preDelay = 0f;
    }

    [Header("Meta")]
    public string waveName = "New Wave";

    [Header("SubWaves")]
    public List<SubWave> subWaves = new List<SubWave>();
}