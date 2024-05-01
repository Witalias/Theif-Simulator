using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class OpenClosePopup : MonoBehaviour
{
    public static event Action<bool> GOpened;
    public static event Action<bool> GOpenedLate;

    [SerializeField] private float _animationDuration = 0.25f;
    [SerializeField] private GameObject _anticlick;
    [SerializeField] private Transform _content;
    [SerializeField] private Button _closeButton;

    private event Action OnOpen;
    private event Action OnClosed;

    private Tween _tween;
    private float _defaultScale;
    private bool _opened;

    private void Awake()
    {
        _defaultScale = _content.localScale.x;
        _content.localScale = Vector3.zero;
        _content.gameObject.SetActive(true);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        HumanAI.GPlayerIsNoticed += Close;
    }

    private void OnDisable()
    {
        HumanAI.GPlayerIsNoticed -= Close;
    }

    public void SubscribeOnOpened(Action action) => OnOpen += action;

    public void UnsubscribeOnOpened(Action action) => OnOpen -= action;

    public void SubscribeOnClosed(Action action) => OnClosed += action;

    public void UnsubscribeOnClosed(Action action) => OnClosed -= action;

    public void Open()
    {
        if (_opened)
            return;

        _opened = true;
        _anticlick.SetActive(true);
        _tween.Kill();
        _tween = DOTween.Sequence()
            .Append(_content.DOScale(_defaultScale + 0.1f, _animationDuration))
            .Append(_content.DOScale(_defaultScale, 0.2f))
            .Play();
        //_content.DOScale(_defaultScale, _animationDuration);
        OnOpen?.Invoke();
        GOpened?.Invoke(true);
        GOpenedLate?.Invoke(true);
    }

    public void Close()
    {
        if (!_opened)
            return;

        AudioManager.Instanse.Play(AudioType.Tap);
        _opened = false;
        _anticlick.SetActive(false);
        _tween.Kill();
        _tween = DOTween.Sequence()
            .Append(_content.DOScale(_defaultScale + 0.1f, 0.2f))
            .Append(_content.DOScale(Vector3.zero, _animationDuration))
            .OnComplete(() => OnClosed?.Invoke())
            .Play();
        //_content.DOScale(Vector3.zero, _animationDuration);
        GOpened?.Invoke(false);
        GOpenedLate?.Invoke(false);
    }
}
