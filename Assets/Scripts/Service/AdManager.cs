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

#if YG_PLUGIN_YANDEX_GAME
    private void OnEnable()
    {
        YandexGame.RewardVideoEvent += OnRewardShowed;
    }

    private void OnDisable()
    {
        YandexGame.RewardVideoEvent -= OnRewardShowed;
    }
#endif

    public void ShowReward(UnityAction action)
    {
#if YG_PLUGIN_YANDEX_GAME
        _currentRewardAction = action;
        YandexGame.RewVideoShow(0);
#endif
    }

    public void ShowInterstitial()
    {
#if YG_PLUGIN_YANDEX_GAME
        YandexGame.FullscreenShow();
#endif
    }

#if YG_PLUGIN_YANDEX_GAME
    private void OnRewardShowed(int _)
    {
        _currentRewardAction?.Invoke();
        _currentRewardAction = null;
        if (TaskManager.Instance != null)
            TaskManager.Instance.ProcessTask(TaskType.ViewAds, 1);
    }
#endif
}
