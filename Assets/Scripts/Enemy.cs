using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public enum Type { Smidget, Barbarian, Supreme }
    public Type enemyType;

    [Header("Stats")]
    public float maxHP;
    public float speed; // Map units per second roughly
    public int goldValue;

    [Header("UI")]
    public Image hpBarFill; // Assign the World Space Canvas Image
    public GameObject coinPrefab; // Prefab with CoinBehavior script

    [Header("Difficulty Scaling (per-wave)")]
    [Tooltip("Fractional HP increase per wave (e.g. 0.18 = +18% HP each wave)")]
    public float hpIncreasePerWave = 0.18f;
    [Tooltip("Fractional speed increase per wave (set to 0 to keep enemies slow across waves)")]
    public float speedIncreasePerWave = 0.0f;
    [Tooltip("Fractional gold increase per wave")]
    public float goldIncreasePerWave = 0.20f;
    [Tooltip("Flat armor (damage reduction) added per wave")]
    public float armorPerWave = 0.01f;

    private float currentHP;
    private float tParam = 0; // Where we are on the curve (0 to 1)
    private BezierPath path;
    private Renderer rend;
    private Color originalColor;

    // Runtime modifiers
    private float armor = 0f;      // 0..1 (fraction of damage mitigated)
    private float regenRate = 0f;  // HP per second (optional)

    // now accepts an optional wave index so enemies can scale with progression
    public void Initialize(BezierPath p, Type type, int wave = 1)
    {
        path = p;
        enemyType = type;
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;

        // Base stats by type
        switch (type)
        {
            // Slower base speeds so waves feel crowded and tanks/cores still stand out
            case Type.Smidget:
                speed = 0.08f; maxHP = 50; goldValue = 1; armor = 0f; regenRate = 0f; break; // much slower base speed
            case Type.Barbarian:
                speed = 0.05f; maxHP = 100; goldValue = 3; armor = 0.05f; regenRate = 0f; break;
            case Type.Supreme:
                speed = 0.02f; maxHP = 200; goldValue = 7; armor = 0.12f; regenRate = 1.5f; break;
        }

        // Apply wave scaling (wave = 1 => no change)
        int waveIndex = Mathf.Max(1, wave);
        float hpMultiplier = 1f + (waveIndex - 1) * hpIncreasePerWave;
        float speedMultiplier = 1f + (waveIndex - 1) * speedIncreasePerWave;
        float goldMultiplier = 1f + (waveIndex - 1) * goldIncreasePerWave;

        maxHP = Mathf.RoundToInt(maxHP * hpMultiplier);
        speed *= speedMultiplier;
        goldValue = Mathf.Max(1, Mathf.CeilToInt(goldValue * goldMultiplier));

        // Small per-wave armor stacking
        armor += (waveIndex - 1) * armorPerWave;
        armor = Mathf.Clamp01(armor);

        currentHP = maxHP;
    }

    void Update()
    {
        if (path == null) return;

        // Regen (optional for some enemy types)
        if (regenRate > 0f && currentHP < maxHP)
        {
            currentHP = Mathf.Min(maxHP, currentHP + regenRate * Time.deltaTime);
            // Smoothly update HP bar while regenerating
            if (hpBarFill != null)
                hpBarFill.fillAmount = Mathf.Lerp(hpBarFill.fillAmount, currentHP / maxHP, Time.deltaTime * 5f);
        }

        // Move along bezier
        tParam += Time.deltaTime * speed * 0.5f; // Multiplier to normalize speed
        transform.position = path.GetPoint(tParam);

        if (tParam >= 1f)
        {
            GameManager.Instance.TakePlayerDamage();

            if (WaveManager.Instance != null)
            {
                WaveManager.Instance.EnemyDefeated();
            }
            Destroy(gameObject);
        }
    }

    public void TakeDamage(float damage)
    {
        // Armor mitigates a fraction of incoming damage
        float effective = damage * (1f - armor);
        currentHP -= effective;

        // 1. Lerp HP Bar
        StartCoroutine(AnimateHPBar());

        // 2. Juice: Flash Material
        StartCoroutine(Juice.FlashColor(rend, Color.red, originalColor, 0.1f));

        if (currentHP <= 0) Die();
    }

    IEnumerator AnimateHPBar()
    {
        float targetFill = currentHP / maxHP;
        float startFill = hpBarFill.fillAmount;
        float t = 0;
        while(t < 1)
        {
            t += Time.deltaTime * 5f; // Fast lerp
            hpBarFill.fillAmount = Mathf.Lerp(startFill, targetFill, t);
            yield return null;
        }
    }

    void Die()
    {
        // Spawn Coin and fly it to UI
        GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);
        coin.GetComponent<CoinBehavior>().StartFly(goldValue);
        
        WaveManager.Instance.EnemyDefeated();
        Destroy(gameObject);
    }
}
