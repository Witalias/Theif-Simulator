using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using YG;
using UnityEngine.SceneManagement;

public class GameData : MonoBehaviour
{
    public static GameData Instanse { get; private set; } = null;

    [SerializeField] private ResourceInfo[] _resourceData;

    [Header("Language")]
    [SerializeField] private bool _loadLanguageFromYG;
    [SerializeField] private Language _language = Language.Russian;

    [Header("Properties")]
    [SerializeField] private float _appearHackingZonesRadius = 20.0f;
    [SerializeField] private int _hackingXPReward;
    [SerializeField] private int _theftXPReward;
    [SerializeField] private int _theftValuableXPReward;
    [SerializeField, Tooltip("Ќасколько больше скорость персонажа от базовой внутри зданий")]
    private float _playerMovingSpeedIndoorDelta = -10.0f;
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
    private float _playerMovingSpeedBase;
    private float _tapBonusTimePercents;
    private float _fillSpeedForHoldButton;
    private int _soldItemsCount;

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
    public Transform PrisonSpawnPoint => _prisonSpawnPoint;
    public Transform InitialPlayerSpawnPoint => _initialPlayerSpawnPoint;
    public string LeaderboardName => _leaderboardName;
    public float PlayerMovingSpeedBase => _playerMovingSpeedBase;
    public float PlayerMovingSpeedIndoor => _playerMovingSpeedBase + _playerMovingSpeedIndoorDelta;
    public float TapBonusTimePercents => _tapBonusTimePercents;
    public float FillSpeedForHoldButton => _fillSpeedForHoldButton;

    private void Awake()
    {
        Instanse = this;

        if (!YandexGame.savesData.isFirstSession && YandexGame.savesData.ShouldDeleteSave)
            YandexGame.ResetSaveProgress();
        YandexGame.savesData.ShouldDeleteSave = false;
        YandexGame.SaveProgress();

        _resources = _resourceData.ToDictionary(resource => resource.Type);
        Backpack = new(_resourcesPanel);
        PlayerLevel = new(_xpBar);

        if (SaveLoad.HasMoneySave)
            Money = YandexGame.savesData.Money;
        Backpack.SetMoney(Money);

        _soldItemsCount = YandexGame.savesData.SoldItemsCount;

        if (_loadLanguageFromYG)
            LoadLanguage();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.Backspace))
        {
            YandexGame.ResetSaveProgress();
            YandexGame.SaveProgress();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public Sprite GetResourceSprite(ResourceType type) => _resources[type].Sprite;

    public AudioType GetResourceSound(ResourceType type) => _resources[type].Sound;

    public int GetResourcePrice(ResourceType type) => _resources[type].Price;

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
        YandexGame.NewLeaderboardScores(GameData.Instanse.LeaderboardName, _soldItemsCount);
    }

    public void AddMoney(int value, bool assignTask = true)
    {
        Money = Mathf.Clamp(Money + value, 0, int.MaxValue);
        GameData.Instanse.Backpack.SetMoney(Money);

        if (assignTask && value > 0)
            TaskManager.Instance.ProcessTask(TaskType.EarnMoney, value);

        SaveLoad.SaveMoney(Money);
    }

    public void UpdateTotalSecrets(int remains) => TotalSecretsFounded = MaxSecretsCount - remains;

    private void LoadLanguage()
    {
        Language = YandexGame.EnvironmentData.language switch
        {
            "ru" => Language.Russian,
            _ => Language.English,
        };
    }
}
