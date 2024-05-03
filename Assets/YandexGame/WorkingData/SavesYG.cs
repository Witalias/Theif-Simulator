
using System.Collections.Generic;

namespace YG
{
    [System.Serializable]
    public class SavesYG
    {
        // "Технические сохранения" для работы плагина (Не удалять)
        public int idSave;
        public bool isFirstSession = true;
        public string language = "ru";
        public bool promptDone;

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
        public string PlayerPosition;
        public string DayPhase;
        public bool MusicEnabled = true;

        public string TaskType;
        public string RequiredResource;
        public int CurrentTaskProgress;
        public int TaskRequirement;
        public int TaskRewardMoney;
        public int TaskRewardXP;

        public List<string> DailyMissionData = new();
        public string LastDailyMissionUpdateTime;
        public string DailyProgress;
    }
}
