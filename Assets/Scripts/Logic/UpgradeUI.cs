
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private CustomerPoolingSystem poolingSystem;

    [SerializeField] private TMP_Text costLabel;

    private void OnEnable()
    {
        Services.Backend.EconomyUpdated += RefreshButton;
    }

    private void OnDisable()
    {
        Services.Backend.EconomyUpdated -= RefreshButton;
    }

    private void Start()
    {
        RefreshButton();
    }

    public void Buy()
    {
        if (!upgradeManager.BuyUpgrade())
            return;

        poolingSystem.AddCustomer();

        RefreshButton();
    }

    private void RefreshButton()
    {
        bool alreadyUpgraded = upgradeManager.CurrentLevel > 0;

        costLabel.text = alreadyUpgraded ? "Owned" : upgradeManager.GetNextUpgradeCost().ToString();
        upgradeButton.interactable = !alreadyUpgraded;

        if (alreadyUpgraded)
            upgradeButton.image.color = Color.gray;
    }
}
