using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class Upgrade : MonoBehaviour
{
    public static event Action GUpgraded;

    [SerializeField] private UpgradeType _type;
    [SerializeField] private UpgradeValues _values;
    [SerializeField] private Effect[] _effects;
    [SerializeField] private int _level = 1;
    [SerializeField] private Color _highlightColor;
    [SerializeField] private TMP_Text _increaseTo;
    [SerializeField] private TMP_Text _costText;
    [SerializeField] private UIBar _upgradeBar;
    [SerializeField] private Button _buyButton;
    [SerializeField] private Button _adButton;

    public bool IsMaxLevel => _level >= _values.Data.Length;
    public int Level => _level;
    public UpgradeType Type => _type;

    public void CheckInteractableButtons()
    {
        _buyButton.interactable = !IsMaxLevel && GameData.Instanse.Money >= _values.Data[_level].Cost;
        _adButton.interactable = !IsMaxLevel && YandexGame.savesData.TutorialDone;
    }

    public void CheckInteractableButtons(out bool buyButtonWasNonInteractable)
    {
        buyButtonWasNonInteractable = false;
        if (!_buyButton.interactable)
        {
            var previous = _buyButton.interactable;
            CheckInteractableButtons();
            buyButtonWasNonInteractable = _buyButton.interactable != previous;
        }
    }

    private void Awake()
    {
        _buyButton.onClick.AddListener(OnBuyButtonPressed);
        _adButton.onClick.AddListener(OnAdButtonPressed);
    }

    public void Initialize(int level)
    {
        _level = Mathf.Clamp(level, 1, _values.Data.Length);

        GameData.Instanse.SetUpgradableValue(_type, _values.Data[_level - 1].Value);

        Refresh();
        CheckInteractableButtons();
    }

    private void OnBuyButtonPressed()
    {
        if (IsMaxLevel || GameData.Instanse.Money < _values.Data[_level].Cost)
            return;

        GameData.Instanse.AddMoney(-_values.Data[_level].Cost);
        Purchase();
    }

    private void OnAdButtonPressed()
    {
        if (IsMaxLevel)
            return;

        AdManager.Instance.ShowReward(Purchase);
    }

    private void Purchase()
    {
        GameData.Instanse.SetUpgradableValue(_type, _values.Data[_level].Value);
        AudioManager.Instanse.Play(AudioType.Buy);
        _level++;
        Refresh();
        GUpgraded?.Invoke();
        MetricaSender.PlayerUpgrade(_type, _level);
        TaskManager.Instance.ProcessTask(TaskType.BuyUpgrade, 1);
        TaskManager.Instance.ProcessTask(TaskType.TutorialBuyUpgrade, 1);
    }

    private void Refresh()
    {
        var upgradeValue =  IsMaxLevel ? _values.Data[_level - 1].Value : _values.Data[_level].Value;
        SetIncreaseToText((float)Math.Round(upgradeValue, 2));
        SetCostText(IsMaxLevel ? Translation.GetMaximumName() : _values.Data[_level].Cost.ToString());
        SetBarValue(_level - 1, _values.Data.Length - 1);
    }

    private void SetIncreaseToText(float value)
    {
        _increaseTo.text = $"{Translation.GetIncreaseToName()}:";
        if (IsMaxLevel)
            _increaseTo.text = $"{Translation.GetIncreaseToNameInPast()}:";
        _increaseTo.text += $" <color=#{ColorUtility.ToHtmlStringRGB(_highlightColor)}>{value}</color>";
    }

    private void SetCostText(string value) => _costText.text = $"{value}";

    private void SetBarValue(float value, float maxValue) => _upgradeBar.SetValue(value, maxValue);

    [Serializable]
    public class Effect
    {
        public float Value;
        public int Cost;
    }
}
