using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UIHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static event Action<bool> GHoldButtonActived;

    [SerializeField] private Color _negativeColor;
    [SerializeField] private Color _positiveColor;
    [SerializeField] private GameObject _content;
    [SerializeField] private Image _filledImage;
    [SerializeField] private CanvasGroup _canvasGroup;

    private Image _button;
    private Tween _pulseTween;
    private Action _actionDone;
    private Action _actionAbort;
    private bool _mouseDown;

    public void OnPointerDown(PointerEventData eventData)
    {
        _mouseDown = true;
        _pulseTween?.Kill();
        _pulseTween = transform.DOScale(0.9f, 0.25f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _mouseDown = false;
        _pulseTween?.Kill();

        if (_content.activeSelf)
            _pulseTween = BuildPulseAnimation();
    }

    private void Awake()
    {
        _button = GetComponent<Image>();
    }

    private void OnEnable()
    {
        Lootable.GShowHoldButton += Show;
        MovementController.GPlayerCaught += Abort;
        HumanAI.GPlayerIsNoticed += Abort;
        OpenClosePopup.GOpened += OnOpenPopup;
    }

    private void OnDisable()
    {
        Lootable.GShowHoldButton -= Show;
        MovementController.GPlayerCaught -= Abort;
        HumanAI.GPlayerIsNoticed -= Abort;
        OpenClosePopup.GOpened -= OnOpenPopup;
    }

    private void Update()
    {
        if (_mouseDown)
            OnHold();
    }

    private void OnHold()
    {
        if (!_content.activeSelf)
            return;

        _filledImage.fillAmount += Time.deltaTime * GameData.Instanse.FillSpeedForHoldButton;
        _filledImage.color = Color.Lerp(_negativeColor, _positiveColor, _filledImage.fillAmount);

        if (_filledImage.fillAmount >= 1.0f)
        {
            _actionDone?.Invoke();
            SetActive(false);
        }
    }

    private void Abort()
    {
        if (!_content.activeSelf)
            return;

        _actionAbort?.Invoke();
        SetActive(false);
    }

    private void OnOpenPopup(bool arg)
    {
        Abort();
    }

    private void Show(Action actionDone, Action actionAbort)
    {
        _actionDone = actionDone;
        _actionAbort = actionAbort;
        SetActive(true);
    }

    private void SetActive(bool value)
    {
        _content.SetActive(value);
        _button.enabled = value;

        if (value)
        {
            _filledImage.fillAmount = 0.0f;
            _canvasGroup.alpha = 0.0f;
            _canvasGroup.DOFade(1.0f, 0.5f);
            _pulseTween?.Kill();
            _pulseTween = BuildPulseAnimation();
        }
        else
        {
            _actionAbort = null;
            _actionDone = null;
        }
        GHoldButtonActived?.Invoke(value);
    }

    private Tween BuildPulseAnimation()
    {
        return transform
            .DOScale(1.15f, 0.3f)
            .From(1.0f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }
}
