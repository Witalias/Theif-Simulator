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
            [ResourceType.Bottle] = "Áóòûëêà",
            [ResourceType.Sneakers] = "Êğîññîâêè",
            [ResourceType.Watch] = "×àñû",
            [ResourceType.Phone] = "Òåëåôîí",
            [ResourceType.Ring] = "Êîëüöî",
            [ResourceType.Diamond] = "Àëìàç",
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
            [ResourceType.Bottle] = "Áóòûëîê",
            [ResourceType.Sneakers] = "Êğîññîâîê",
            [ResourceType.Watch] = "×àñîâ",
            [ResourceType.Phone] = "Òåëåôîíîâ",
            [ResourceType.Ring] = "Êîëåö",
            [ResourceType.Diamond] = "Àëìàçîâ",
        }
    };

    private readonly static Dictionary<Language, string> _maximumName = new()
    {
        [Language.English] = "MAX",
        [Language.Russian] = "ÌÀÊÑ"
    };

    private readonly static Dictionary<Language, string> _completeName = new()
    {
        [Language.English] = "COMPLETED",
        [Language.Russian] = "ÇÀÂÅĞØÅÍÎ"
    };

    private readonly static Dictionary<Language, string> _levelNameAbbreviated = new()
    {
        [Language.English] = "LVL",
        [Language.Russian] = "ÓĞ"
    };

    private readonly static Dictionary<Language, string> _tapTapName = new()
    {
        [Language.English] = "TAP TAP",
        [Language.Russian] = "ÒÀÏ ÒÀÏ"
    };

    private readonly static Dictionary<Language, string> _clickClickName = new()
    {
        [Language.English] = "CLICK CLICK",
        [Language.Russian] = "ÊËÈÊ ÊËÈÊ"
    };

    private readonly static Dictionary<Language, string> _holdName = new()
    {
        [Language.English] = "HOLD",
        [Language.Russian] = "ÓÄÅĞÆÈÂÀÉ"
    };

    private readonly static Dictionary<Language, string> _theftName = new()
    {
        [Language.English] = "Theft",
        [Language.Russian] = "Âîğîâñòâî"
    };

    private readonly static Dictionary<Language, string> _hackingName = new()
    {
        [Language.English] = "Hacking",
        [Language.Russian] = "Âçëîì"
    };

    private readonly static Dictionary<Language, string> _increaseToName = new()
    {
        [Language.English] = "INCREASE TO",
        [Language.Russian] = "ÓÂÅËÈ×ÈÒÜ ÄÎ"
    };

    private readonly static Dictionary<Language, string> _increaseToNameInPast = new()
    {
        [Language.English] = "INCREASED TO",
        [Language.Russian] = "ÓÂÅËÈ×ÅÍÎ ÄÎ"
    };

    private readonly static Dictionary<Language, string> _rewardName = new()
    {
        [Language.English] = "REWARD",
        [Language.Russian] = "ÍÀÃĞÀÄÀ"
    };

    private readonly static Dictionary<Language, string> _noticedName = new()
    {
        [Language.English] = "NOTICED",
        [Language.Russian] = "ÇÀÌÅ×ÅÍ"
    };

    private readonly static Dictionary<Language, string> _fullBackpackName = new()
    {
        [Language.English] = "FULL BACKPACK",
        [Language.Russian] = "ÏÎËÍÛÉ ĞŞÊÇÀÊ"
    };

    private readonly static Dictionary<Language, string> _newLevelName = new()
    {
        [Language.English] = "NEW LEVEL",
        [Language.Russian] = "ÍÎÂÛÉ ÓĞÎÂÅÍÜ"
    };

    private readonly static Dictionary<Language, string> _dogName = new()
    {
        [Language.English] = "ANGRY DOG",
        [Language.Russian] = "ÇËÀß ÑÎÁÀÊÀ"
    };

    private readonly static Dictionary<Language, string> _secretName = new()
    {
        [Language.English] = "SECRETS FOUND",
        [Language.Russian] = "ÑÅÊĞÅÒÎÂ ÍÀÉÄÅÍÎ"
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
}
