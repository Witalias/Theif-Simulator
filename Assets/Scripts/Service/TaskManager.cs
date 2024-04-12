using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using YG;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }

    [SerializeField] private TaskData[] _taskData;
    [SerializeField] private TaskPanel _taskPanel;

    private TaskType _currentTask;
    private ResourceType _requiredResource;
    private int _requiredCount;
    private int _currentCount;
    private int _rewardMoney;
    private int _rewardXP;
    private bool _taskIsActive;
    private Dictionary<TaskType, TaskData> _tasks;
    private readonly List<TaskType> _availableTasks = new()
    {
        TaskType.EarnMoney,
        TaskType.HackHouse,
        TaskType.SellItems,
        TaskType.BuyUpgrade,
        TaskType.SellCertainItems,
        TaskType.TheftCertainItems,
        TaskType.TheftItems,
        TaskType.EarnXP,
        TaskType.RobContainers
    };
    private readonly List<ResourceType> _availableResources = new()
    {
        ResourceType.Bottle,
        ResourceType.Sneakers
    };

    public static event Action<ResourceType, int, int, int> GPlayResourceAnimation;
    public static event Action<TaskType> GTaskCompleted;

    private void Awake()
    {
        Instance = this;
        _tasks = _taskData.ToDictionary(data => data.Type, data => data);
    }

    private void Start()
    {
        Load();
    }

    /// <summary>
    /// Запустить новое задание. Предыдущее задание будет удалено.
    /// </summary>
    /// <param name="type">Тип задания</param>
    /// <param name="requiredCount">Требуемое количество</param>
    /// <param name="rewardMoney">Награда в деньгах. Если отсутствует, следует указать -1</param>
    /// <param name="rewardXP">Награда в опыте. Если отсутствует, следует указать -1</param>
    /// <param name="resetProgress">Сбросить текущий прогресс по заданию</param>
    public void StartTask(TaskType type, int requiredCount, int rewardMoney = -1,
        int rewardXP = -1, bool resetProgress = true)
    {
        var randomRequiredResource = _availableResources[UnityEngine.Random.Range(0, _availableResources.Count)];
        StartTask(type, requiredCount, randomRequiredResource, rewardMoney, rewardXP, resetProgress);
    }

    public void StartTask(TaskType type, int requiredCount, ResourceType requiredResource,
        int rewardMoney = -1, int rewardXP = -1, bool resetProgress = true)
    {
        _currentTask = type;
        _requiredCount = requiredCount;
        _rewardMoney = Mathf.Clamp(rewardMoney, 0, int.MaxValue);
        _rewardXP = Mathf.Clamp(rewardXP, 0, int.MaxValue);
        if (resetProgress)
            _currentCount = 0;

        Sprite taskIcon;
        var isResourceTask = (type == TaskType.TheftCertainItems || type == TaskType.SellCertainItems);
        if (isResourceTask)
        {
            _requiredResource = requiredResource;
            taskIcon = GameData.Instanse.GetResourceSprite(requiredResource);
        }
        else
        {
            taskIcon = _tasks[type].Icon;
        }
        UpdateProgressBar();

        if (_taskPanel != null)
            _taskPanel.Show(taskIcon, GetTaskDescription(), rewardMoney, rewardXP, UpdateProgressBar);

        _taskIsActive = true;
        Save();
    }

    public void StartRandomTask()
    {
        var task = _currentTask;
        if (task is not TaskType.UnlockArea && LevelManager.Instance.ExistsActiveUnlockArea)
        {
            task = TaskType.UnlockArea;
        }
        else
        {
            while (task == _currentTask)
                task = _availableTasks[UnityEngine.Random.Range(0, _availableTasks.Count)];
        }
        var data = _tasks[task];
        var requiredCount = GetMultiplierValue(data.DefaultRequirenment, data.RequirenmentMultiplier);
        var rewardMoney = GetMultiplierValue(data.DefaultRewardMoney, data.RewardMoneyMultiplier);
        var rewardXP = GetMultiplierValue(data.DefaultRewardXP, data.RewardXPMultiplier);
        StartTask(task, requiredCount, rewardMoney, rewardXP);
    }

    public void RemoveAvailableTask(TaskType task)
    {
        if (_availableTasks.Contains(task))
            _availableTasks.Remove(task);
    }

    public void AddAvailableResources(params ResourceType[] types)
    {
        _availableResources.AddRange(types);
    }

    public void ProcessTask(TaskType incomeTask, ResourceType incomeResource, int count)
    {
        if (!_taskIsActive || incomeTask != _currentTask || incomeResource != _requiredResource)
            return;

        AddProgress(count);
    }

    public void ProcessTask(TaskType incomeTask, int count)
    {
        if (!_taskIsActive || incomeTask != _currentTask)
            return;

        AddProgress(count);
    }

    private void AddProgress(int value)
    {
        _currentCount += value;
        UpdateProgressBar();

        if (_currentCount >= _requiredCount)
            Complete();
        else
            Save();
    }

    private void Complete()
    {
        if (_rewardMoney > 0)
        {
            GameData.Instanse.AddMoney(_rewardMoney, false);
            AudioManager.Instanse.Play(AudioType.GetMoney);
        }
        if (_rewardXP > 0)
            GameData.Instanse.PlayerLevel.AddXP(_rewardXP);
        GPlayResourceAnimation?.Invoke(ResourceType.Bottle, 0, _rewardXP, _rewardMoney);
        GTaskCompleted?.Invoke(_currentTask);
        AudioManager.Instanse.Play(AudioType.TaskCompleted);
        _taskPanel.ActiveConfetti();
        _taskIsActive = false;
        if (YandexGame.savesData.TutorialDone)
            DOVirtual.DelayedCall(2.0f, StartRandomTask);
    }

    private int GetMultiplierValue(int defaultValue, float multiplier) =>
        defaultValue + (int)Mathf.Floor(multiplier * (GameData.Instanse.PlayerLevel.Level - 1));

    private string GetTaskDescription()
    {
        return GameData.Instanse.Language switch
        {
            Language.English => _currentTask switch
            {
                TaskType.SellItems => $"Sell {_requiredCount} items",
                TaskType.SellCertainItems => $"Sell {_requiredCount} {Translation.GetResourceName(_requiredResource, true).ToLower()}",
                TaskType.TheftItems => $"Theft {_requiredCount} items",
                TaskType.TheftCertainItems => $"Theft {_requiredCount} {Translation.GetResourceName(_requiredResource, true).ToLower()}",
                TaskType.EarnMoney => $"Earn {_requiredCount} money",
                TaskType.BuyUpgrade => $"Buy {_requiredCount} upgrade",
                TaskType.HackHouse => $"Hack {_requiredCount} buildings",
                TaskType.EarnXP => $"Earn {_requiredCount} experience",
                TaskType.RobContainers => $"Rob {_requiredCount} containers",
                TaskType.UnlockArea => $"Unlock new area",
                TaskType.TutorialCrackDoors => $"Crack the door",
                TaskType.TutorialRobHouse => $"Rob the house",
                TaskType.TutorialSellItems => $"Sell items",
                TaskType.TutorialBuyUpgrade => $"Buy upgrade",
                TaskType.TutorialBuyZone => $"Buy zone",
                _ => "",
            },
            Language.Russian => _currentTask switch
            {
                TaskType.SellItems => $"Продай прдеметы – {_requiredCount}",
                TaskType.SellCertainItems => $"Продай {_requiredCount} {Translation.GetResourceName(_requiredResource, true).ToLower()}",
                TaskType.TheftItems => $"Укради предметы – {_requiredCount}",
                TaskType.TheftCertainItems => $"Укради {_requiredCount} {Translation.GetResourceName(_requiredResource, true).ToLower()}",
                TaskType.EarnMoney => $"Заработай {_requiredCount} денег",
                TaskType.BuyUpgrade => $"Купи {_requiredCount} улучшение",
                TaskType.HackHouse => $"Взломай дома – {_requiredCount}",
                TaskType.EarnXP => $"Заработай {_requiredCount} опыта",
                TaskType.RobContainers => $"Ограбь контейнеры – {_requiredCount}",
                TaskType.UnlockArea => $"Открой новую зону",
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

    private void UpdateProgressBar()
    {
        if (_taskPanel == null)
            return;

        _taskPanel.SetBarValue(_currentCount, _requiredCount);
    }

    private void Save()
    {
        if (!YandexGame.savesData.TutorialDone)
            return;

        SaveLoad.SaveTask(_currentTask, _requiredResource, _currentCount, _requiredCount, 
            _rewardMoney, _rewardXP);
    }

    private void Load()
    {
        if (!YandexGame.savesData.TutorialDone)
            return;

        if (SaveLoad.HasTaskSave)
        {
            var saves = YandexGame.savesData;
            var task = Enum.Parse<TaskType>(saves.TaskType);
            var requiredResource = Enum.Parse<ResourceType>(saves.RequiredResource);
            _currentCount = saves.CurrentTaskProgress;
            StartTask(task, saves.TaskRequirement, requiredResource, saves.TaskRewardMoney, saves.TaskRewardXP, false);
        }
        else
        {
            StartRandomTask();
        }    
    }
}
