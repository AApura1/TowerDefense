using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int gold = 500;
    public int playerHealth = 10;
    
    [Header("UI Refs")]
    public Canvas canvas;
    public Transform coinCounterUI;
    public TMP_Text goldText;
    public GameObject damageVignette; // A red UI panel
    public GameObject pauseMenu;

    // Add these to your existing GameManager.cs
    public GameObject activeTowerToBuild; // The prefab
    public int activeBuildCost;           // The cost of that prefab

    public TMP_Text healthText;

    [Header("UI Groups")]
    public GameObject buildMenu; // Drag the 'BuildMenu' object here
    public GameObject gameOverPanel;

    void Awake() { Instance = this; UpdateGoldText(gold); UpdateHealthText(playerHealth); }

    void GameOver()
    {
        Time.timeScale = 0; // Freeze the game
        gameOverPanel.SetActive(true);
        buildMenu.SetActive(false);
        
        // Requirement: Add lerp scaling to the UI opening
        gameOverPanel.transform.localScale = Vector3.zero;
        StartCoroutine(AnimateGameOverUI());
    }

    IEnumerator AnimateGameOverUI()
    {
        float duration = 0.5f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // Use unscaled because time is 0
            float t = elapsed / duration;
            
            // Smooth scaling from 0 to 1
            gameOverPanel.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
            yield return null;
        }
        gameOverPanel.transform.localScale = Vector3.one;
    }

    void Update()
    {
        // Toggle Pause with Escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (Input.GetMouseButtonDown(0))
    {
        // 1. Check kung button ang clinick
        if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // 2. Check kung pwedeng isara ang UI
        // Kung kaka-click lang sa Tower (openTimer > 0), hihintayin muna natin
        if (UpgradeUI.Instance.CanClose())
        {
            UpgradeUI.Instance.Close();
        }
    }
    }
    public void AddGold(int amount)
    {
        int start = gold;
        gold += amount;
        // Juice: Count up slowly
        StartCoroutine(Juice.CountUp(goldText, start, gold, 1.0f));
    }

    public void SpendGold(int amount)
    {
        gold -= amount;
        UpdateGoldText(gold);
    }

    void UpdateGoldText(int val) { goldText.text = val.ToString(); }
    void UpdateHealthText(int val) { healthText.text = "Health: " + val.ToString(); }

    public void TakePlayerDamage()
    {
        playerHealth--;
        UpdateHealthText(playerHealth);
        // Juice: Camera Shake
        StartCoroutine(Juice.Shake(Camera.main.transform, 0.3f, 0.2f));
        
        // Juice: Visual Vignette Flash
        StartCoroutine(FlashVignette());
        
        // SFX here (AudioSource.PlayOneShot...)

        if(playerHealth <= 0) GameOver();
    }

    IEnumerator FlashVignette()
    {
        damageVignette.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        damageVignette.SetActive(false);
    }
    
    private IEnumerator AnimatePauseMenu(Vector3 start, Vector3 end)
    {
        float duration = 0.3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Must use unscaledDeltaTime because timeScale is 0!
            elapsed += Time.unscaledDeltaTime; 
            float t = elapsed / duration;
            
            // Lerp the scale for the "Juice" requirement
            pauseMenu.transform.localScale = Vector3.Lerp(start, end, t);
            yield return null;
        }
        pauseMenu.transform.localScale = end;
    }
    public void TogglePause()
    {
        if (!pauseMenu.activeSelf)
        {
            pauseMenu.SetActive(true);
            buildMenu.SetActive(false);
            Time.timeScale = 0; // Freeze the game world
            // Start the Juiced Scale Lerp
            StartCoroutine(AnimatePauseMenu(Vector3.zero, Vector3.one));
        }
        else
        {
            Time.timeScale = 1; // Resume
            buildMenu.SetActive(true);
            pauseMenu.SetActive(false);
        }
    }

    public void RestartGame()
    {
        // 1. Ensure Time is flowing before reloading
        Time.timeScale = 1;
        
        // 2. Get the current active scene and reload it
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}