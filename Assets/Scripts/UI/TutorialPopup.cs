using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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

    public void OpenVisibility() => Open(TutorialPopupContentType.Visibility);

    public void OpenAngryDog() => Open(TutorialPopupContentType.AngryDog);

    public void OpenBuildingUpgrades() => Open(TutorialPopupContentType.BuildingUpgrades);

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
