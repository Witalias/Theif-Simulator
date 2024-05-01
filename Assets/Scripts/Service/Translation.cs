using System.Collections.Generic;

public static class Translation
{
    private readonly static Dictionary<Language, Dictionary<ResourceType, string>> _resourceNames = new()
    {
        [Language.English] = new Dictionary<ResourceType, string>
        {
            [ResourceType.Bottle] = "Bottle",
            [ResourceType.Sneakers] = "Sneakers",
            [ResourceType.Watch] = "Watch",
            [ResourceType.Phone] = "Phone",
            [ResourceType.Ring] = "Ring",
            [ResourceType.Diamond] = "Diamond",
        },
        [Language.Russian] = new Dictionary<ResourceType, string>
        {
            [ResourceType.Bottle] = "Бутылка",
            [ResourceType.Sneakers] = "Кроссовки",
            [ResourceType.Watch] = "Часы",
            [ResourceType.Phone] = "Телефон",
            [ResourceType.Ring] = "Кольцо",
            [ResourceType.Diamond] = "Алмаз",
        }
    };

    private readonly static Dictionary<Language, Dictionary<ResourceType, string>> _resourceNamesPlural = new()
    {
        [Language.English] = new Dictionary<ResourceType, string>
        {
            [ResourceType.Bottle] = "Bottles",
            [ResourceType.Sneakers] = "Sneakers",
            [ResourceType.Watch] = "Watches",
            [ResourceType.Phone] = "Phones",
            [ResourceType.Ring] = "Rings",
            [ResourceType.Diamond] = "Diamonds",
        },
        [Language.Russian] = new Dictionary<ResourceType, string>
        {
            [ResourceType.Bottle] = "Бутылок",
            [ResourceType.Sneakers] = "Кроссовок",
            [ResourceType.Watch] = "Часов",
            [ResourceType.Phone] = "Телефонов",
            [ResourceType.Ring] = "Колец",
            [ResourceType.Diamond] = "Алмазов",
        }
    };

    private readonly static Dictionary<Language, Dictionary<BoosterType, string>> _boosterNames = new()
    {
        [Language.English] = new Dictionary<BoosterType, string>
        {
            [BoosterType.DoubleMovementSpeed] = "Movement speed x2",
            [BoosterType.DoubleItemPrices] = "Item price x2",
            [BoosterType.InfinityCapacity] = "Unlimited backpack",
            [BoosterType.DoubleActionSpeed] = "Action speed x2",
        },
        [Language.Russian] = new Dictionary<BoosterType, string>
        {
            [BoosterType.DoubleMovementSpeed] = "Скорость движения x2",
            [BoosterType.DoubleItemPrices] = "Цена предметов x2",
            [BoosterType.InfinityCapacity] = "Бесконечный рюкзак",
            [BoosterType.DoubleActionSpeed] = "Скорость действий x2",
        }
    };

    private readonly static Dictionary<Language, Dictionary<BoosterType, string>> _boosterDescriptions = new()
    {
        [Language.English] = new Dictionary<BoosterType, string>
        {
            [BoosterType.DoubleMovementSpeed] = "Increase your movement speed by 2 times!",
            [BoosterType.DoubleItemPrices] = "All items are sold for 2 times more expensive!",
            [BoosterType.InfinityCapacity] = "Carry items without limits!",
            [BoosterType.DoubleActionSpeed] = "Increase your hacking and stealing speed by 2 times!",
        },
        [Language.Russian] = new Dictionary<BoosterType, string>
        {
            [BoosterType.DoubleMovementSpeed] = "Увеличь свою скорость движения в 2 раза!",
            [BoosterType.DoubleItemPrices] = "Все предметы продаются в 2 раза дороже!",
            [BoosterType.InfinityCapacity] = "Переноси предметы без ограничений!",
            [BoosterType.DoubleActionSpeed] = "Увеличь скорость взлома и воровства в 2 раза!",
        }
    };

    private readonly static Dictionary<Language, string> _maximumName = new()
    {
        [Language.English] = "MAX",
        [Language.Russian] = "МАКС"
    };

    private readonly static Dictionary<Language, string> _completeName = new()
    {
        [Language.English] = "COMPLETED",
        [Language.Russian] = "ЗАВЕРШЕНО"
    };

    private readonly static Dictionary<Language, string> _levelNameAbbreviated = new()
    {
        [Language.English] = "LVL",
        [Language.Russian] = "УР"
    };

    private readonly static Dictionary<Language, string> _tapTapName = new()
    {
        [Language.English] = "TAP TAP",
        [Language.Russian] = "ТАП ТАП"
    };

    private readonly static Dictionary<Language, string> _clickClickName = new()
    {
        [Language.English] = "CLICK CLICK",
        [Language.Russian] = "КЛИК КЛИК"
    };

    private readonly static Dictionary<Language, string> _holdName = new()
    {
        [Language.English] = "HOLD",
        [Language.Russian] = "УДЕРЖИВАЙ"
    };

    private readonly static Dictionary<Language, string> _theftName = new()
    {
        [Language.English] = "Theft",
        [Language.Russian] = "Воровство"
    };

    private readonly static Dictionary<Language, string> _hackingName = new()
    {
        [Language.English] = "Hacking",
        [Language.Russian] = "Взлом"
    };

    private readonly static Dictionary<Language, string> _increaseToName = new()
    {
        [Language.English] = "INCREASE TO",
        [Language.Russian] = "УВЕЛИЧИТЬ ДО"
    };

    private readonly static Dictionary<Language, string> _increaseToNameInPast = new()
    {
        [Language.English] = "INCREASED TO",
        [Language.Russian] = "УВЕЛИЧЕНО ДО"
    };

    private readonly static Dictionary<Language, string> _rewardName = new()
    {
        [Language.English] = "REWARD",
        [Language.Russian] = "НАГРАДА"
    };

    private readonly static Dictionary<Language, string> _noticedName = new()
    {
        [Language.English] = "NOTICED",
        [Language.Russian] = "ЗАМЕЧЕН"
    };

    private readonly static Dictionary<Language, string> _fullBackpackName = new()
    {
        [Language.English] = "FULL BACKPACK",
        [Language.Russian] = "ПОЛНЫЙ РЮКЗАК"
    };

    private readonly static Dictionary<Language, string> _newLevelName = new()
    {
        [Language.English] = "NEW LEVEL",
        [Language.Russian] = "НОВЫЙ УРОВЕНЬ"
    };

    private readonly static Dictionary<Language, string> _dogName = new()
    {
        [Language.English] = "ANGRY DOG",
        [Language.Russian] = "ЗЛАЯ СОБАКА"
    };

    private readonly static Dictionary<Language, string> _secretName = new()
    {
        [Language.English] = "SECRETS FOUND",
        [Language.Russian] = "СЕКРЕТОВ НАЙДЕНО"
    };

    private readonly static Dictionary<Language, Dictionary<UpgradeType, string>> _upgradeNames = new()
    {
        [Language.English] = new()
        {
            [UpgradeType.BackpackCapacity] = "Capacity",
            [UpgradeType.HackingSpeed] = "Hacking Speed",
            [UpgradeType.MoveSpeed] = "Move Speed",
            [UpgradeType.TheftSpeed] = "Theft Speed"
        },
        [Language.Russian] = new()
        {
            [UpgradeType.BackpackCapacity] = "Вместимость",
            [UpgradeType.HackingSpeed] = "Скорость взлома",
            [UpgradeType.MoveSpeed] = "Скорость движения",
            [UpgradeType.TheftSpeed] = "Скорость воровства"
        }
    };

    public static string GetResourceName(ResourceType type, bool plural = false)
    {
        return plural
            ? _resourceNamesPlural[GameData.Instanse.Language][type]
            : _resourceNames[GameData.Instanse.Language][type];
    }

    public static string GetMaximumName() => _maximumName[GameData.Instanse.Language];

    public static string GetCompleteName() => _completeName[GameData.Instanse.Language];

    public static string GetLevelNameAbbreviated() => _levelNameAbbreviated[GameData.Instanse.Language];

    public static string GetTapTapName() => _tapTapName[GameData.Instanse.Language];

    public static string GetClickClickName() => _clickClickName[GameData.Instanse.Language];

    public static string GetHoldName() => _holdName[GameData.Instanse.Language];

    public static string GetTheftName() => _theftName[GameData.Instanse.Language];

    public static string GetHackingName() => _hackingName[GameData.Instanse.Language];

    public static string GetIncreaseToName() => _increaseToName[GameData.Instanse.Language];

    public static string GetIncreaseToNameInPast() => _increaseToNameInPast[GameData.Instanse.Language];

    public static string GetRewardName() => _rewardName[GameData.Instanse.Language];

    public static string GetNoticedName() => _noticedName[GameData.Instanse.Language];

    public static string GetFullBackpackName() => _fullBackpackName[GameData.Instanse.Language];

    public static string GetNewLevelName() => _newLevelName[GameData.Instanse.Language];

    public static string GetAngryDogName() => _dogName[GameData.Instanse.Language];

    public static string GetSecretName() => _secretName[GameData.Instanse.Language];

    public static string GetUpgradeName(UpgradeType type) => _upgradeNames[GameData.Instanse.Language][type];

    public static string GetBoosterName(BoosterType type) => _boosterNames[GameData.Instanse.Language][type];

    public static string GetBoosterDescription(BoosterType type) => _boosterDescriptions[GameData.Instanse.Language][type];
}
