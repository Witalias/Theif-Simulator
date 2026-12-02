using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
#if YG_PLUGIN_YANDEX_GAME
using YG;
#endif

public static class SaveLoad
{
#if YG_PLUGIN_YANDEX_GAME
    // Бэкенд Яндекс.Игр: данные лежат в YandexGame.savesData,
    // Flush() сохраняет их через плагин.
    private static SavesYG Data => YandexGame.savesData;

    private static void Flush() => YandexGame.SaveProgress();

    public static void ResetProgress() => YandexGame.ResetSaveProgress();
#else
    // Бэкенд PlayerPrefs: все данные хранятся одним JSON-объектом.
    private const string SaveKey = "SaveLoad.Data";

    private static SaveData _data;

    private static SaveData Data
    {
        get
        {
            if (_data == null)
                _data = LoadData();
            return _data;
        }
    }

    private static void Flush()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }
    
    public static void ResetProgress() => _data = new SaveData { isFirstSession = false };

    private static SaveData LoadData()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return new SaveData();

        var json = PlayerPrefs.GetString(SaveKey);
        if (string.IsNullOrEmpty(json))
            return new SaveData();

        try
        {
            return JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
        }
        catch (Exception e)
        {
            Debug.LogError($"SaveLoad: не удалось прочитать сохранение, будет создано новое. {e.Message}");
            return new SaveData();
        }
    }

    [Serializable]
    private class SaveData
    {
        // "Технические сохранения" для логики первого запуска (не удалять)
        public bool isFirstSession = true;
        public bool ShouldDeleteSave = true;

        public bool TutorialDone;
        public bool TutorialCrackDoorDone;
        public bool TutorialRobHouseDone;
        public bool TutorialSellItemsDone;
        public bool TutorialBuyUpgradeDone;
        public bool TutorialBuyZoneDone;
        public bool TutorialEnterBuildingWithEnemyDone;
        public bool TutorialLootSafeDone;
        public bool TutorialBuildingUpgradesDone;
        public bool TutorialVisibilityDone;
        public bool TutorialAngryDogDone;

        public int Level = -1;
        public int CurrentXP;
        public int Money = -1;
        public int SoldItemsCount;
        public List<string> ResourceData = new();
        public List<string> UpgradeData = new();
        public List<string> BuildingData = new();
        public List<string> UnlockAreaData = new();
        public List<string> SeparateLootableData = new();
        public List<int> RemovedChestIDs = new();
        public string PlayerPosition = "";
        public string DayPhase = "";
        public bool MusicEnabled = true;

        public string TaskType = "";
        public string RequiredResource = "";
        public int CurrentTaskProgress;
        public int TaskRequirement;
        public int TaskRewardMoney;
        public int TaskRewardXP;

        public List<string> DailyMissionData = new();
        public string LastDailyMissionUpdateTime = "";
        public string DailyProgress = "";
    }
#endif

    public static bool HasLevelSave => Data.Level >= 0;
    public static bool HasMoneySave => Data.Money >= 0;
    public static bool HasResourcesSave => Data.ResourceData.Count > 0;
    public static bool HasUpgradesSave => Data.UpgradeData.Count > 0;
    public static bool HasBuildingsSave => Data.BuildingData.Count > 0;
    public static bool HasUnlockAreasSave => Data.UnlockAreaData.Count > 0;
    public static bool HasSeparateLootablesSave => Data.SeparateLootableData.Count > 0;
    public static bool HasChestsSave => Data.RemovedChestIDs.Count > 0;
    public static bool HasDailyMissionsSave => Data.DailyMissionData.Count > 0;
    public static bool HasPlayerPositionSave => !string.IsNullOrEmpty(Data.PlayerPosition);
    public static bool HasTaskSave => !string.IsNullOrEmpty(Data.TaskType);
    public static bool HasDayPhaseSave => !string.IsNullOrEmpty(Data.DayPhase);

    public static bool TutorialDone => Data.TutorialDone;
    public static bool TutorialCrackDoorDone => Data.TutorialCrackDoorDone;
    public static bool TutorialRobHouseDone => Data.TutorialRobHouseDone;
    public static bool TutorialSellItemsDone => Data.TutorialSellItemsDone;
    public static bool TutorialBuyUpgradeDone => Data.TutorialBuyUpgradeDone;
    public static bool TutorialBuyZoneDone => Data.TutorialBuyZoneDone;
    public static bool TutorialEnterBuildingWithEnemyDone => Data.TutorialEnterBuildingWithEnemyDone;
    public static bool TutorialLootSafeDone => Data.TutorialLootSafeDone;
    public static bool TutorialBuildingUpgradesDone => Data.TutorialBuildingUpgradesDone;
    public static bool TutorialVisibilityDone => Data.TutorialVisibilityDone;
    public static bool TutorialAngryDogDone => Data.TutorialAngryDogDone;

    public static bool MusicEnabled => Data.MusicEnabled;
    public static int Level => Data.Level;
    public static int CurrentXP => Data.CurrentXP;
    public static int Money => Data.Money;
    public static int SoldItemsCount => Data.SoldItemsCount;
    public static bool IsFirstSession => Data.isFirstSession;

    public static bool ShouldDeleteSave
    {
        get => Data.ShouldDeleteSave;
        set => Data.ShouldDeleteSave = value;
    }

    /// <summary>Принудительно записывает текущее состояние в активный бэкенд.</summary>
    public static void Save() => Flush();

    public static void SaveTutorialDoneBoolean(bool value)
    {
        Data.TutorialDone = value;
        Flush();
    }

    public static void SaveTutorialCrackDoorDoneBoolean(bool value)
    {
        Data.TutorialCrackDoorDone = value;
        Flush();
    }

    public static void SaveTutorialRobHouseDoneBoolean(bool value)
    {
        Data.TutorialRobHouseDone = value;
        Flush();
    }

    public static void SaveTutorialSellItemsDoneBoolean(bool value)
    {
        Data.TutorialSellItemsDone = value;
        Flush();
    }

    public static void SaveTutorialBuyUpgradeDoneBoolean(bool value)
    {
        Data.TutorialBuyUpgradeDone = value;
        Flush();
    }

    public static void SaveTutorialBuyZoneDoneBoolean(bool value)
    {
        Data.TutorialBuyZoneDone = value;
        Flush();
    }

    public static void SaveTutorialEnterBuildingWithEnemyDoneBoolean(bool value)
    {
        Data.TutorialEnterBuildingWithEnemyDone = value;
        Flush();
    }

    public static void SaveTutorialLootSafeDoneBoolean(bool value)
    {
        Data.TutorialLootSafeDone = value;
        Flush();
    }

    public static void SaveTutorialBuildingUpgradesDoneBoolean(bool value)
    {
        Data.TutorialBuildingUpgradesDone = value;
        Flush();
    }

    public static void SaveTutorialVisibilityDoneBoolean(bool value)
    {
        Data.TutorialVisibilityDone = value;
        Flush();
    }

    public static void SaveTutorialAngryDogDoneBoolean(bool value)
    {
        Data.TutorialAngryDogDone = value;
        Flush();
    }

    public static void SaveLevel(int value, int currentXP)
    {
        Data.Level = value;
        Data.CurrentXP = currentXP;
        Flush();
    }

    public static void SaveMoney(int value)
    {
        Data.Money = value;
        Flush();
    }

    public static void SaveSoldItemsCount(int value)
    {
        Data.SoldItemsCount = value;
        Flush();
    }

    public static void SaveLastDailyMissionUpdateTime(DateTime value)
    {
        Data.LastDailyMissionUpdateTime = value.ToString();
        Flush();
    }

    public static void SaveDayPhase(DayCycleType value)
    {
        Data.DayPhase = value.ToString();
        Flush();
    }

    public static void SaveMusicEnabledBoolean(bool value)
    {
        Data.MusicEnabled = value;
        Flush();
    }

    public static void SaveTask(TaskType taskType, ResourceType requiredResource, int progress,
        int requirement, int rewardMoney, int rewardXP)
    {
        Data.TaskType = taskType.ToString();
        Data.RequiredResource = requiredResource.ToString();
        Data.CurrentTaskProgress = progress;
        Data.TaskRequirement = requirement;
        Data.TaskRewardMoney = rewardMoney;
        Data.TaskRewardXP = rewardXP;
        Flush();
    }

    public static void SaveResources(Dictionary<ResourceType, int> resources)
    {
        Data.ResourceData.Clear();
        foreach (var resource in resources)
        {
            var data = $"{resource.Key}:{resource.Value}";
            Data.ResourceData.Add(data);
        }
        Flush();
    }

    public static void SaveUpgradeLevels(IEnumerable<Upgrade> upgrades)
    {
        Data.UpgradeData.Clear();
        foreach (var upgrade in upgrades)
        {
            var data = $"{upgrade.Type}:{upgrade.Level}";
            Data.UpgradeData.Add(data);
        }
        Flush();
    }

    public static void SaveBuildings(IEnumerable<Building.SavedData> buildings)
    {
        Data.BuildingData.Clear();
        foreach (var building in buildings)
            Data.BuildingData.Add(JsonUtility.ToJson(building));
        Flush();
    }

    public static void SaveUnlockAreas(IEnumerable<UnlockArea.SavedData> unlockAreas)
    {
        Data.UnlockAreaData.Clear();
        foreach (var unlockArea in unlockAreas)
            Data.UnlockAreaData.Add(JsonUtility.ToJson(unlockArea));
        Flush();
    }

    public static void SaveSeparateLootables(IEnumerable<Lootable.SavedData> lootables)
    {
        Data.SeparateLootableData.Clear();
        foreach (var lootable in lootables)
            Data.SeparateLootableData.Add(JsonUtility.ToJson(lootable));
        Flush();
    }

    public static void SaveDailyMissions(IEnumerable<DailyTaskSlot.SavedData> missions, DailyProgressBar.SavedData dailyProgress)
    {
        Data.DailyMissionData.Clear();
        foreach (var mission in missions)
            Data.DailyMissionData.Add(JsonUtility.ToJson(mission));
        Data.DailyProgress = JsonUtility.ToJson(dailyProgress);
        Flush();
    }

    public static void SaveRemovedChest(int id)
    {
        Data.RemovedChestIDs.Add(id);
        Flush();
    }

    public static void SavePlayerPosition(Vector3 position)
    {
        Data.PlayerPosition = JsonUtility.ToJson(position);
        Flush();
    }

    public static Dictionary<ResourceType, int> LoadResources()
    {
        return Data.ResourceData
                .Select(data => data.Split(':'))
                .ToDictionary(data => Enum.Parse<ResourceType>(data[0]), data => int.Parse(data[1]));
    }

    public static Dictionary<UpgradeType, int> LoadUpgradeLevels()
    {
        return Data.UpgradeData
                .Select(data => data.Split(':'))
                .ToDictionary(data => Enum.Parse<UpgradeType>(data[0]), data => int.Parse(data[1]));
    }

    public static Dictionary<int, Building.SavedData> LoadBuildings()
    {
        return Data.BuildingData
            .Select(data => JsonUtility.FromJson<Building.SavedData>(data))
            .ToDictionary(data => data.ID);
    }

    public static Dictionary<int, UnlockArea.SavedData> LoadUnlockAreas()
    {
        return Data.UnlockAreaData
            .Select(data => JsonUtility.FromJson<UnlockArea.SavedData>(data))
            .ToDictionary(data => data.ID);
    }

    public static Dictionary<int, Lootable.SavedData> LoadSeparateLootables()
    {
        return Data.SeparateLootableData
            .Select(data => JsonUtility.FromJson<Lootable.SavedData>(data))
            .ToDictionary(data => data.ID);
    }

    public static DailyTaskSlot.SavedData[] LoadDailyMissions()
    {
        return Data.DailyMissionData
            .Select(data => JsonUtility.FromJson<DailyTaskSlot.SavedData>(data))
            .ToArray();
    }

    public static Vector3 LoadPlayerPosition()
    {
        return JsonUtility.FromJson<Vector3>(Data.PlayerPosition);
    }

    public static DateTime LoadLastDailyMissionUpdateTime()
    {
        return DateTime.Parse(Data.LastDailyMissionUpdateTime);
    }

    public static DailyProgressBar.SavedData LoadDailyProgress()
    {
        return JsonUtility.FromJson<DailyProgressBar.SavedData>(Data.DailyProgress);
    }

    public static DayCycleType LoadDayPhase()
    {
        return Enum.Parse<DayCycleType>(Data.DayPhase);
    }

    public static void LoadTask(out TaskType taskType, out ResourceType requiredResource, out int progress,
        out int requirement, out int rewardMoney, out int rewardXP)
    {
        taskType = Enum.Parse<TaskType>(Data.TaskType);
        requiredResource = Enum.Parse<ResourceType>(Data.RequiredResource);
        progress = Data.CurrentTaskProgress;
        requirement = Data.TaskRequirement;
        rewardMoney = Data.TaskRewardMoney;
        rewardXP = Data.TaskRewardXP;
    }

    public static bool IsChestRemoved(int id) => Data.RemovedChestIDs.Contains(id);
}
