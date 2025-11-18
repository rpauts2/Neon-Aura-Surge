using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    [Header("UI Elements")]
    public Slider healthBar;
    public TextMeshProUGUI healthText;
    public Slider xpBar;
    public TextMeshProUGUI levelText;
    public GameObject levelUpPanel;
    public Button[] upgradeButtons;
    public TextMeshProUGUI[] upgradeButtonTexts;
    public TextMeshProUGUI[] upgradeDescriptionTexts;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        UpdateUI();
    }
    
    public void ShowLevelUpMenu()
    {
        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(true);
            InitializeUpgradeButtons();
            Time.timeScale = 0f;
        }
    }
    
    public void HideLevelUpMenu()
    {
        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
    
    private void InitializeUpgradeButtons()
    {
        var playerProgress = PlayerProgress.Instance;
        if (playerProgress == null) return;
        
        var upgrades = playerProgress.GetAvailableUpgrades(upgradeButtons.Length);
        
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            if (i < upgrades.Count)
            {
                int index = i; // Для замыкания
                var upgrade = upgrades[i];
                upgradeButtonTexts[i].text = upgrade.name;
                upgradeDescriptionTexts[i].text = upgrade.description;
                upgradeButtons[i].onClick.RemoveAllListeners();
                upgradeButtons[i].onClick.AddListener(() => OnUpgradeSelected(upgrade));
                upgradeButtons[i].gameObject.SetActive(true);
            }
            else
            {
                upgradeButtons[i].gameObject.SetActive(false);
            }
        }
    }
    
    private void OnUpgradeSelected(UpgradeOption upgrade)
    {
        PlayerProgress.Instance?.ApplyUpgrade(upgrade);
        HideLevelUpMenu();
        UpdateUI();
    }
    
    public void UpdateUI()
    {
        var playerProgress = PlayerProgress.Instance;
        if (playerProgress == null) return;
        
        // Обновляем здоровье
        if (healthBar != null)
        {
            healthBar.maxValue = playerProgress.maxHealth;
            healthBar.value = playerProgress.currentHealth;
        }
        
        if (healthText != null)
        {
            healthText.text = $"{playerProgress.currentHealth}/{playerProgress.maxHealth}";
        }
        
        // Обновляем опыт
        if (xpBar != null)
        {
            xpBar.maxValue = playerProgress.xpToNextLevel;
            xpBar.value = playerProgress.currentXP;
        }
        
        if (levelText != null)
        {
            levelText.text = $"Уровень: {playerProgress.currentLevel}";
        }
    }
    
    [ContextMenu("Показать меню улучшений")]
    public void TestShowLevelUpMenu()
    {
        ShowLevelUpMenu();
    }
    
    public void OnContinueButton()
    {
        HideLevelUpMenu();
    }
}