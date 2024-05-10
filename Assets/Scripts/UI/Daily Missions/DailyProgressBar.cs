using System;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class DailyProgressBar : MonoBehaviour
{
    [SerializeField] private DailyChest[] _chests;
    [SerializeField] private UIBar _bar;
    [SerializeField] private TMP_Text _progressText;

    private readonly SavedData _savedData = new();
    private int _nextChestIndex;
    private int _currentValue;

    public int MaxValue { get; private set; } = 100;
    public int RewardStep => MaxValue / _chests.Length;

    public void Initialize(Action onChestRewardReceived)
    {
        UpdateProgressBar();
        foreach (var chest in _chests)
            chest.SubscribeOnRewardReceived(onChestRewardReceived);
    }

    public SavedData Save()
    {
        _savedData.Progress = _currentValue;
        _savedData.ChestIsOpenStates = _chests.Select(chest => chest.IsTaken).ToArray();
        return _savedData;
    }

    public void Load(SavedData data)
    {
        _currentValue = data.Progress;
        UpdateProgressBar();
        _nextChestIndex = _currentValue / RewardStep;
        for (var i = 0; i < _nextChestIndex; i++)
        {
            if (data.ChestIsOpenStates[i])
                _chests[i].Open();
            else
                _chests[i].SetAvailable(true);
        }
    }

    public void AddProgress(int value)
    {
        if (_nextChestIndex < _chests.Length)
        {
            var previousValue = _currentValue;
            _currentValue += value;
            UpdateProgressBar();
            var valueToNextChest = RewardStep * (_nextChestIndex + 1);
            if (previousValue < valueToNextChest && _currentValue >= valueToNextChest)
                _chests[_nextChestIndex++].SetAvailable(true);
        }
    }

    public void Refresh()
    {
        _currentValue = 0;
        _nextChestIndex = 0;
        UpdateProgressBar();
        foreach (var chest in _chests)
            chest.SetAvailable(false);
    }

    private void UpdateProgressBar()
    {
        _bar.SetValue(Mathf.Clamp(_currentValue, 0, MaxValue), MaxValue);
        _progressText.text = _currentValue.ToString();
    }

    [Serializable]
    public class SavedData
    {
        public int Progress;
        public bool[] ChestIsOpenStates;
    }
}
