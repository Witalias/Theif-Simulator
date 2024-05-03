using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using YG;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    private UnityAction _currentRewardAction;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        YandexGame.RewardVideoEvent += OnRewardShowed;
    }

    private void OnDisable()
    {
        YandexGame.RewardVideoEvent -= OnRewardShowed;
    }

    public void ShowReward(UnityAction action)
    {
        _currentRewardAction = action;
        YandexGame.RewVideoShow(0);
    }

    public void ShowInterstitial()
    {
        YandexGame.FullscreenShow();
    }

    private void OnRewardShowed(int _)
    {
        _currentRewardAction?.Invoke();
        _currentRewardAction = null;
        if (TaskManager.Instance != null)
            TaskManager.Instance.ProcessTask(TaskType.ViewAds, 1);
    }
}
