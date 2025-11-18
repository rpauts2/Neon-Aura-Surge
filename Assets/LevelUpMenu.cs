using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelUpMenu : MonoBehaviour
{
    public Button[] upgradeButtons;
    public TextMeshProUGUI[] upgradeTexts;
    public TextMeshProUGUI[] descriptionTexts;
    
    private void Start()
    {
        gameObject.SetActive(false);
    }
    
    public void ShowMenu()
    {
        gameObject.SetActive(true);
        SetupUpgradeButtons();
        Time.timeScale = 0f;
    }
    
    public void HideMenu()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
    
    private void SetupUpgradeButtons()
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
                upgradeTexts[i].text = upgrade.name;
                descriptionTexts[i].text = upgrade.description;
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
        HideMenu();
    }
}