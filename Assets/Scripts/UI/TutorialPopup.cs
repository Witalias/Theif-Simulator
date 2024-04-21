using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using YG;

public class TutorialPopup : MonoBehaviour
{
    [SerializeField] private OpenClosePopup _popup;
    [SerializeField] private ContentData[] _contents;

    private Dictionary<TutorialPopupContentType, GameObject> _contentObjects;
    private TutorialPopupContentType _currentContentType;

    private void Awake()
    {
        _contentObjects = _contents.ToDictionary(content => content.Type, content => content.Content);
    }

    private void OnEnable()
    {
        _popup.SubscribeOnClosed(OnClosed);
        TutorialSystem.GShowTutorialPopup += Open;
    }

    private void OnDisable()
    {
        _popup.UnsubscribeOnClosed(OnClosed);
        TutorialSystem.GShowTutorialPopup -= Open;
    }

    public void Open(TutorialPopupContentType contentType)
    {
        _currentContentType = contentType;
        _contentObjects[contentType].SetActive(true);
        _popup.Open();
    }

    public void OpenVisibility()
    {
        if (!YandexGame.savesData.TutorialVisibilityDone)
        {
            Open(TutorialPopupContentType.Visibility);
            SaveLoad.SaveTutorialVisibilityDoneBoolean(true);
            MetricaSender.TutorialStep("Окно с механикой сна");
        }
    }

    public void OpenAngryDog()
    {
        if (!YandexGame.savesData.TutorialAngryDogDone)
        {
            Open(TutorialPopupContentType.AngryDog);
            SaveLoad.SaveTutorialAngryDogDoneBoolean(true);
            MetricaSender.TutorialStep("Окно с собакой");
        }
    }

    public void OpenBuildingUpgrades()
    {
        if (!YandexGame.savesData.TutorialBuildingUpgradesDone)
        {
            Open(TutorialPopupContentType.BuildingUpgrades);
            SaveLoad.SaveTutorialBuildingUpgradesDoneBoolean(true);
            MetricaSender.TutorialStep("Окно с улучшениями зданий");
        }
    }

    private void OnClosed()
    {
        _contentObjects[_currentContentType].SetActive(false);
    }

    [Serializable]
    private class ContentData
    {
        public TutorialPopupContentType Type;
        public GameObject Content;
    }
}
