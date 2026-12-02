using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using YG;
using UnityEngine.SceneManagement;
using System;

public class GameData : MonoBehaviour
{
    public static GameData Instanse { get; private set; } = null;

    [SerializeField] private ResourceInfo[] _resourceData;
    [SerializeField] private BoosterData[] _boosterData;

    [Header("Language")]
    [SerializeField] private bool _loadLanguageFromYG;
    [SerializeField] private Language _language = Language.Russian;

    [Header("Properties")]
    [SerializeField] private float _appearHackingZonesRadius = 20.0f;
    [SerializeField] private int _hackingXPReward;
    [SerializeField] private int _theftXPReward;
    [SerializeField] private int _theftValuableXPReward;
    [SerializeField] private int _dailyTaskMinCount;
    [SerializeField] private int _dailyTaskUpdateTime = 86400;
    [SerializeField, Tooltip("Ќасколько больше скорость персонажа от базовой внутри зданий")]
    private float _playerMovingSpeedIndoorDelta = -10.0f;
    [SerializeField] private float _boosterShowingDelay = 30.0f;
    [SerializeField] private float _boosterHidingDelay = 30.0f;
    [SerializeField] private int[] _xpRequirenments;

    [Header("Leaderboard")]
    [SerializeField] private string _leaderboardName;

    [Header("Points")]
    [SerializeField] private Transform _prisonSpawnPoint;
    [SerializeField] private Transform _initialPlayerSpawnPoint;

    [Header("Scene")]
    [SerializeField] private ResourcesPanel _resourcesPanel;
    [SerializeField] private XPBar _xpBar;

    private Dictionary<ResourceType, ResourceInfo> _resources;
    private Dictionary<BoosterType, BoosterData> _boosters;
    private float _playerMovingSpeedBase;
    private float _tapBonusTimePercents;
    private float _fillSpeedForHoldButton;
    private int _soldItemsCount;
    private float _playerMovingSpeedMultiplier = 1.0f;
    private float _priceMultiplier = 1.0f;
    private float _actionSpeedMultiplier = 1.0f;

    public static event Action GOnMoneyChanged;

    public Language Language { get => _language; set => _language = value; }
    public BackpackController Backpack { get; private set; }
    public PlayerLevelController PlayerLevel { get; private set; }
    public int Money { get; private set; }
    public int MaxSecretsCount { get; set; }
    public int TotalSecretsFounded { get; private set; }
    public float AppearHackingZonesDistance => _appearHackingZonesRadius;
    public int HackingXPReward => _hackingXPReward;
    public int TheftXPReward => _theftXPReward;
    public int TheftValuableXPReward => _theftValuableXPReward;
    public int DailyTaskMinCount => _dailyTaskMinCount;
    public int DailyTaskUpdateDeadline => _dailyTaskUpdateTime;
    public Transform PrisonSpawnPoint => _prisonSpawnPoint;
    public Transform InitialPlayerSpawnPoint => _initialPlayerSpawnPoint;
    public string LeaderboardName => _leaderboardName;
    public float PlayerMovingSpeedBase => _playerMovingSpeedBase * _playerMovingSpeedMultiplier;
    public float PlayerMovingSpeedIndoor => PlayerMovingSpeedBase + _playerMovingSpeedIndoorDelta;
    public float TapBonusTimePercents => _tapBonusTimePercents * _actionSpeedMultiplier;
    public float FillSpeedForHoldButton => _fillSpeedForHoldButton * _actionSpeedMultiplier;
    public float BoosterShowingDelay => _boosterShowingDelay;
    public float BoosterHidingDelay => _boosterHidingDelay;
    public float PlayerMovingSpeedMultiplier { set => _playerMovingSpeedMultiplier = value; }
    public float PriceMultiplier { set => _priceMultiplier = value; }
    public float ActionSpeedMultiplier { set => _actionSpeedMultiplier = value; }

    private void Awake()
    {
        Instanse = this;

        if (!SaveLoad.IsFirstSession && SaveLoad.ShouldDeleteSave)
            SaveLoad.ResetProgress();
        SaveLoad.ShouldDeleteSave = false;
        SaveLoad.Save();

        _resources = _resourceData.ToDictionary(resource => resource.Type);
        _boosters = _boosterData.ToDictionary(booster => booster.Type);
        Backpack = new(_resourcesPanel);
        PlayerLevel = new(_xpBar);

        if (SaveLoad.HasMoneySave)
            Money = SaveLoad.Money;
        Backpack.SetMoney(Money);

        _soldItemsCount = SaveLoad.SoldItemsCount;

        if (_loadLanguageFromYG)
            LoadLanguage();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.Backspace))
        {
            SaveLoad.ResetProgress();
            SaveLoad.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public Sprite GetResourceSprite(ResourceType type) => _resources[type].Sprite;

    public AudioType GetResourceSound(ResourceType type) => _resources[type].Sound;

    public int GetResourceTotalPrice(ResourceType type, out int basePrice)
    {
        basePrice = _resources[type].Price;
        return (int)(basePrice * _priceMultiplier);
    }

    public BoosterData GetBoosterData(BoosterType type) => _boosters[type]; 

    /// <returns>≈сли требовани€ дл€ переданного уровн€ нет, вернЄт -1.</returns>
    public int GetXPRequirenment(int level)
    {
        if (level > _xpRequirenments.Length)
            return -1;
        return _xpRequirenments[level - 1];
    }

    public float GetUpgradableValue(UpgradeType type)
    {
        return type switch
        {
            UpgradeType.MoveSpeed => PlayerMovingSpeedBase,
            UpgradeType.HackingSpeed => TapBonusTimePercents,
            UpgradeType.TheftSpeed => FillSpeedForHoldButton,
            UpgradeType.BackpackCapacity => Backpack.Capacity,
            _ => 0.0f,
        };
    }

    public void SetUpgradableValue(UpgradeType type, float value)
    {
        switch (type)
        {
            case UpgradeType.MoveSpeed: _playerMovingSpeedBase = value; break;
            case UpgradeType.HackingSpeed: _tapBonusTimePercents = value; break;
            case UpgradeType.TheftSpeed: _fillSpeedForHoldButton = value; break;
            case UpgradeType.BackpackCapacity: Backpack.SetCapacity((int)value); break;
        }
    }

    public void AddSoldItemsCount(int value)
    {
        _soldItemsCount += value;
        SaveLoad.SaveSoldItemsCount(_soldItemsCount);
#if YG_PLUGIN_YANDEX_GAME
        YandexGame.NewLeaderboardScores(GameData.Instanse.LeaderboardName, _soldItemsCount);
#endif
    }

    public void AddMoney(int value, bool assignTask = true)
    {
        Money = Mathf.Clamp(Money + value, 0, int.MaxValue);
        GameData.Instanse.Backpack.SetMoney(Money);

        if (assignTask && value > 0)
            TaskManager.Instance.ProcessTask(TaskType.EarnMoney, value);

        SaveLoad.SaveMoney(Money);
        GOnMoneyChanged?.Invoke();
    }

    public void UpdateTotalSecrets(int remains) => TotalSecretsFounded = MaxSecretsCount - remains;

    private void LoadLanguage()
    {
#if YG_PLUGIN_YANDEX_GAME
        Language = YandexGame.EnvironmentData.language switch
        {
            "ru" => Language.Russian,
            _ => Language.English,
        };
#else
        Language = Language.Russian;
#endif
    }
}
