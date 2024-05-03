using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyTaskSlot : MonoBehaviour
{
    [SerializeField] private TMP_Text _taskText;
    [SerializeField] private TMP_Text _rewardText;
    [SerializeField] private TMP_Text _getButtonText;
    [SerializeField] private UIBar _progressBar;
    [SerializeField] private Button _getButton;

    private event Action OnProgressChanged;
    private event Action OnCompleted;

    private readonly SavedData _savedData = new();
    private TaskType _taskType;
    private ResourceType _requiredResource;
    private int _currentProgress;
    private int _requirenment;
    private int _reward;
    private bool _isReceived;

    public void Initialize(TaskType type, int currentProgress, int requirenment, int diamondReward,
        ResourceType requiredResource, bool isReceived, Action<int> onGetReward)
    {
        _taskType = type;
        _requiredResource = requiredResource;
        _currentProgress = currentProgress;
        _requirenment = requirenment;
        _reward = diamondReward;
        _isReceived = isReceived;
        _rewardText.text = diamondReward.ToString();
        _taskText.text = Translation.GetTaskDecription(type, requirenment, requiredResource);
        _getButton.interactable = false;
        _getButton.onClick.AddListener(() =>
        {
            OnGetButtonPressed();
            onGetReward?.Invoke(_reward);
        });
        if (isReceived)
            _getButtonText.text = Translation.GetReceivedName();
        else
            _getButtonText.text = Translation.GetReceiveName();
        UpdateProgressBar();
        CheckComplete();
    }

    public SavedData Save()
    {
        _savedData.TaskType = _taskType;
        _savedData.RequiredResource = _requiredResource;
        _savedData.CurrentProgress = _currentProgress;
        _savedData.Requirenment = _requirenment;
        _savedData.Reward = _reward;
        _savedData.IsReceived = _isReceived;
        return _savedData;
    }

    //public void Load(SavedData data, Action<int> onGetReward)
    //{
    //    Initialize(data.TaskType, data.CurrentProgress, data.Requirenment, data.Reward,
    //        data.RequiredResource, data.IsReceived, onGetReward);
    //}

    public void ProcessTask(TaskType type, ResourceType requiredResource, int count)
    {
        if (type == _taskType && requiredResource == _requiredResource)
            AddProgress(count);
    }

    public void ProcessTask(TaskType type, int count)
    {
        if (type == _taskType)
            AddProgress(count);
    }

    public void CheckReceived()
    {
        if (_isReceived)
            transform.SetAsLastSibling();
    }

    public void SubscribeOnProgressChanged(Action action) => OnProgressChanged += action;

    public void UnsubscribeOnProgressChanged(Action action) => OnProgressChanged -= action;

    public void SubscibeOnCompleted(Action action) => OnCompleted += action;

    public void UnsubscibeOnCompleted(Action action) => OnCompleted -= action;

    private void AddProgress(int count)
    {
        if (_currentProgress < _requirenment)
        {
            _currentProgress = Mathf.Clamp(_currentProgress + count, 0, _requirenment);
            UpdateProgressBar();
            OnProgressChanged?.Invoke();
            CheckComplete();
        }
    }

    private void CheckComplete()
    {
        if (_currentProgress >= _requirenment && !_isReceived)
        {
            _getButton.interactable = true;
            OnCompleted?.Invoke();
        }
    }

    private void UpdateProgressBar()
    {
        _progressBar.SetValue(_currentProgress, _requirenment);
    }

    private void OnGetButtonPressed()
    {
        _isReceived = true;
        _getButton.interactable = false;
        _getButtonText.text = Translation.GetReceivedName();
        transform.SetAsLastSibling();
        AudioManager.Instanse.Play(AudioType.Tap);
        AudioManager.Instanse.Play(AudioType.TaskCompleted);
    }

    [Serializable]
    public class SavedData
    {
        public TaskType TaskType;
        public ResourceType RequiredResource;
        public int CurrentProgress;
        public int Requirenment;
        public int Reward;
        public bool IsReceived;
    }
}
