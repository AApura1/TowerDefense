using UnityEngine;
public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI Instance;
    public GameObject panel;
    public TMPro.TMP_Text infoText;
    private Tower selectedTower;

    private float openTimer = 0f;

    public bool IsOpen()
    {
        return panel.activeSelf;
    }

    void Awake() { Instance = this; }

    void Start()
    {
        // Siguraduhin na nakatago ang panel pag-load pa lang ng game
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    void Update()
    {
        if (openTimer > 0) openTimer -= Time.deltaTime;
    }

    public bool CanClose()
{
    // Pwede lang isara kung tapos na ang 0.1s delay
    return panel.activeSelf && openTimer <= 0;
}
    public void Open(Tower tower)
    {
        selectedTower = tower;
        panel.SetActive(true);

        // I-update ang text
        infoText.text = tower.type.ToString() + " LVL " + tower.level;

        // I-position ang panel sa tapat ng tower (World to Screen)
        Vector3 screenPos = Camera.main.WorldToScreenPoint(tower.transform.position);
        panel.transform.position = screenPos + new Vector3(0, 100, 0);

        openTimer = 0.1f; // Short delay to prevent immediate closing
    }

    public void OnUpgradeButtonPressed()
    {
        if (selectedTower != null)
        {
            selectedTower.Upgrade();
            Close(); // Isara pagkatapos mag-upgrade
        }
    }

    public void Close() { panel.SetActive(false); }
}