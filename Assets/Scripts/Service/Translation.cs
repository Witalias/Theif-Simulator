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

    private readonly static Dictionary<Language, string> _receiveNames = new()
    {
        [Language.English] = "Receive",
        [Language.Russian] = "Получить"
    };

    private readonly static Dictionary<Language, string> _receivedNames = new()
    {
        [Language.English] = "Received",
        [Language.Russian] = "Получено"
    };

    private readonly static Dictionary<Language, string> _updateRewardNames = new()
    {
        [Language.English] = "Updating rewards",
        [Language.Russian] = "Обновление наград"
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

    public static string GetTaskDecription(TaskType type, int requirenment, ResourceType resourceType = ResourceType.Bottle)
    {
        return GameData.Instanse.Language switch
        {
            Language.English => type switch
            {
                TaskType.SellItems => $"Sell {requirenment} items",
                TaskType.SellCertainItems => $"Sell {requirenment} {Translation.GetResourceName(resourceType, true).ToLower()}",
                TaskType.TheftItems => $"Theft {requirenment} items",
                TaskType.TheftCertainItems => $"Theft {requirenment} {Translation.GetResourceName(resourceType, true).ToLower()}",
                TaskType.EarnMoney => $"Earn {requirenment} money",
                TaskType.BuyUpgrade => $"Buy {requirenment} upgrade",
                TaskType.HackHouse => $"Hack {requirenment} buildings",
                TaskType.EarnXP => $"Earn {requirenment} experience",
                TaskType.RobContainers => $"Rob {requirenment} containers",
                TaskType.UnlockArea => $"Unlock new area",
                TaskType.EnterTheGame => $"Enter the game",
                TaskType.CompleteTasks => $"Complete {requirenment} tasks",
                TaskType.ViewAds => $"View {requirenment} ads",
                TaskType.TutorialCrackDoors => $"Crack the door",
                TaskType.TutorialRobHouse => $"Rob the house",
                TaskType.TutorialSellItems => $"Sell items",
                TaskType.TutorialBuyUpgrade => $"Buy upgrade",
                TaskType.TutorialBuyZone => $"Buy zone",
                _ => "",
            },
            Language.Russian => type switch
            {
                TaskType.SellItems => $"Продай предеметы – {requirenment}",
                TaskType.SellCertainItems => $"Продай {requirenment} {Translation.GetResourceName(resourceType, true).ToLower()}",
                TaskType.TheftItems => $"Укради предметы – {requirenment}",
                TaskType.TheftCertainItems => $"Укради {requirenment} {Translation.GetResourceName(resourceType, true).ToLower()}",
                TaskType.EarnMoney => $"Заработай {requirenment} денег",
                TaskType.BuyUpgrade => $"Купи {requirenment} улучшение",
                TaskType.HackHouse => $"Взломай дома – {requirenment}",
                TaskType.EarnXP => $"Заработай {requirenment} опыта",
                TaskType.RobContainers => $"Ограбь контейнеры – {requirenment}",
                TaskType.UnlockArea => $"Открой новую зону",
                TaskType.EnterTheGame => $"Войди в игру",
                TaskType.CompleteTasks => $"Выполни задания – {requirenment}",
                TaskType.ViewAds => $"Посмотри рекламные ролики – {requirenment}",
                TaskType.TutorialCrackDoors => $"Взломай дверь",
                TaskType.TutorialRobHouse => $"Ограбь дом",
                TaskType.TutorialSellItems => $"Продай предметы",
                TaskType.TutorialBuyUpgrade => $"Купи улучшение",
                TaskType.TutorialBuyZone => $"Купи область",
                _ => "",
            },
            _ => "",
        };
    }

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

    public static string GetReceiveName() => _receiveNames[GameData.Instanse.Language];

    public static string GetReceivedName() => _receivedNames[GameData.Instanse.Language];

    public static string GetUpdateRewardName() => _updateRewardNames[GameData.Instanse.Language];
}
