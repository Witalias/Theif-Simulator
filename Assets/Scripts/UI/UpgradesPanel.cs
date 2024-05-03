using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(OpenClosePopup))]
public class UpgradesPanel : MonoBehaviour
{
    [SerializeField] private Upgrade[] _upgradeSlots;

    private readonly Dictionary<UpgradeType, Upgrade> _upgradesDict = new();
    private OpenClosePopup _popup;
    private bool _maxUpgrades;

    private void Awake()
    {
        _popup = GetComponent<OpenClosePopup>();

        foreach (var upgrade in _upgradeSlots)
            _upgradesDict.Add(upgrade.Type, upgrade);
    }

    private void Start()
    {
        LoadLevels();
    }

    private void OnEnable()
    {
        //_popup.SubscribeOnOpened(UpdateInteractableBuyButtons);
        Upgrade.GUpgraded += OnUpgrade;
        GameData.GOnMoneyChanged += UpdateInteractableBuyButtons;
    }

    private void OnDisable()
    {
        Upgrade.GUpgraded -= OnUpgrade;
        //_popup.UnsubscribeOnOpened(UpdateInteractableBuyButtons);
        GameData.GOnMoneyChanged -= UpdateInteractableBuyButtons;
    }

    private void OnUpgrade()
    {
        UpdateInteractableBuyButtons();
        SaveLoad.SaveUpgradeLevels(_upgradeSlots);

        if (_maxUpgrades)
            return;

        foreach (var upgrade in _upgradeSlots)
        {
            if (!upgrade.IsMaxLevel)
                return;
        }
        TaskManager.Instance.RemoveAvailableTask(TaskType.BuyUpgrade);
        _maxUpgrades = true;
    }

    private void LoadLevels()
    {
        if (SaveLoad.HasUpgradesSave)
        {
            foreach (var upgrade in SaveLoad.LoadUpgradeLevels())
                _upgradesDict[upgrade.Key].Initialize(upgrade.Value);
        }
        else
        {
            foreach (var upgrade in _upgradeSlots)
                upgrade.Initialize(1);
        }
    }

    private void UpdateInteractableBuyButtons()
    {
        foreach (var upgrade in _upgradeSlots)
        {
            upgrade.CheckInteractableButtons(out var buyButtonWasNonInteractable);
            if (buyButtonWasNonInteractable)
                _popup.PayAttention();
        }
    }
}
