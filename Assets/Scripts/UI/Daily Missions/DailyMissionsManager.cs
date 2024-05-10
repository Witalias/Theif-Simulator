using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class DailyMissionsManager : MonoBehaviour
{
    [SerializeField] private DailyTaskData[] _dailyTaskData;
    [SerializeField] private DailyTaskSlot _slotPrefab;
    [SerializeField] private DailyProgressBar _dailyProgressBar;
    [SerializeField] private Transform _taskContainer;
    [SerializeField] private TMP_Text _updateTimer;
    [SerializeField] private OpenClosePopup _popup;

    private readonly List<DailyTaskSlot> _tasks = new();
    private Dictionary<TaskType, DailyTaskData> _dailyTaskDataDict;
    private List<TaskType> _availableTasks;
    private List<ResourceType> _availableResources;

    public List<ResourceType> AvailableResources { set => _availableResources = value; }

    public void Initialize(List<ResourceType> availabeResources)
    {
        _availableResources = availabeResources;
        _dailyTaskDataDict = _dailyTaskData.ToDictionary(data => data.Type);
        _availableTasks = _dailyTaskData.Select(data => data.Type).ToList();
        _dailyProgressBar.Initialize(Save);
        if (SaveLoad.HasDailyMissionsSave)
        {
            _dailyProgressBar.Load(SaveLoad.LoadDailyProgress());
            var lastUpdateTime = SaveLoad.LoadLastDailyMissionUpdateTime();
            var elapsedTime = DateTime.UtcNow - lastUpdateTime;
            if (elapsedTime.Hours < 24)
            {
                var loadedTasks = SaveLoad.LoadDailyMissions();
                foreach (var data in loadedTasks)
                    InstantiateDailyTask(data);
                foreach (var task in _tasks)
                    task.CheckReceived();
            }
            else
            {
                CreateNewTaskAsset();
            }
        }
        else
        {
            CreateNewTaskAsset();
        }
        StartCoroutine(ProcessDailyTimer());
    }

    public void ProcessTask(TaskType incomeTask, ResourceType incomeResource, int count)
    {
        foreach (var task in _tasks)
            task.ProcessTask(incomeTask, incomeResource, count);
    }

    public void ProcessTask(TaskType incomeTask, int count)
    {
        foreach (var task in _tasks)
            task.ProcessTask(incomeTask, count);
    }

    public void RemoveAvailableTask(TaskType task)
    {
        if (_availableTasks.Contains(task))
            _availableTasks.Remove(task);
    }

    private void CreateNewTaskAsset()
    {
        ClearTasks();
        var availabelTasks = new List<TaskType>(_availableTasks);
        var count = Mathf.Min(_availableTasks.Count, GameData.Instanse.DailyTaskMinCount);
        InstantiateDailyTask(TaskType.EnterTheGame, 1, 1, _dailyProgressBar.RewardStep, false, ResourceType.Bottle);
        var rewardSum = _dailyProgressBar.RewardStep;
        for (var i = 1; i < count; i++)
            CreateTask();
        while (rewardSum < _dailyProgressBar.MaxValue && availabelTasks.Count > 0)
            CreateTask();
        PayAttention();
        SaveLoad.SaveLastDailyMissionUpdateTime(DateTime.UtcNow);
        Save();

        void CreateTask()
        {
            var taskType = availabelTasks[UnityEngine.Random.Range(0, availabelTasks.Count)];
            availabelTasks.Remove(taskType);
            var taskData = _dailyTaskDataDict[taskType];
            rewardSum += taskData.Reward;
            var currentProgress = taskType is TaskType.EnterTheGame ? 1 : 0;
            var requiredResource = _availableResources[UnityEngine.Random.Range(0, _availableResources.Count)];
            InstantiateDailyTask(taskType, currentProgress, taskData.Requirenment, taskData.Reward, false, requiredResource);
        }
    }

    private void ClearTasks()
    {
        foreach (var task in _tasks)
        {
            task.UnsubscribeOnProgressChanged(Save);
            task.UnsubscibeOnCompleted(PayAttention);
            Destroy(task.gameObject);
        }
        _tasks.Clear();
    }

    private void InstantiateDailyTask(TaskType type, int currentProgress, int requirenment, int diamondReward, bool isReceived, ResourceType requiredResource)
    {
        var taskSlot = Instantiate(_slotPrefab, _taskContainer);
        taskSlot.Initialize(type, currentProgress, requirenment, diamondReward, requiredResource,
            isReceived, OnReceiveButtonPressed);
        _tasks.Add(taskSlot);
        taskSlot.SubscribeOnProgressChanged(Save);
        taskSlot.SubscibeOnCompleted(PayAttention);
    }

    private void InstantiateDailyTask(DailyTaskSlot.SavedData data)
    {
        InstantiateDailyTask(data.TaskType, data.CurrentProgress, data.Requirenment, data.Reward, data.IsReceived, data.RequiredResource);
    }

    private void OnReceiveButtonPressed(int reward)
    {
        _dailyProgressBar.AddProgress(reward);
        Save();
    }

    private void PayAttention()
    {
        _popup.PayAttention();
    }

    private void Save()
    {
        SaveLoad.SaveDailyMissions(_tasks.Select(task => task.Save()), _dailyProgressBar.Save());
    }

    private IEnumerator ProcessDailyTimer()
    {
        var wait = new WaitForSeconds(1.0f);
        var deadline = TimeSpan.FromSeconds(GameData.Instanse.DailyTaskUpdateDeadline);
        while (true)
        {
            var lastUpdateTime = SaveLoad.LoadLastDailyMissionUpdateTime();
            var elapsedTime = DateTime.UtcNow - lastUpdateTime;
            var remainTime = deadline - elapsedTime;
            _updateTimer.text = $"{Translation.GetUpdateRewardName()}: {remainTime:hh\\:mm\\:ss}";
            if (remainTime.TotalSeconds <= 0)
            {
                _dailyProgressBar.Refresh();
                CreateNewTaskAsset();
            }
            yield return wait;
        }
    }
}
