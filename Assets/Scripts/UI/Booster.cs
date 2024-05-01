using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class Booster : MonoBehaviour
{
    [SerializeField] private float _moveDuration;
    [SerializeField] private Ease _ease;
    [SerializeField] private Button _button;
    [SerializeField] private Transform _hideButtonPoint;
    [SerializeField] private Transform _showButtonPoint;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private Image _icon;
    [SerializeField] private BoosterPopup _boosterPopup;

    private BoosterType _type;
    private int _duration;
    private Tween _showHideTween;
    private Tween _pulsateTween;
    private bool _isShowing;

    private void Awake()
    {
        _button.onClick.AddListener(OnButtonPressed);
    }

    private void OnEnable()
    {
        _boosterPopup.Popup.SubscribeOnOpened(ResetTimer);
        _boosterPopup.Popup.SubscribeOnClosed(HideWithDelay);
        _boosterPopup.SubscribeOnRewarded(ApplyBooster);
    }

    private void OnDisable()
    {
        _boosterPopup.Popup.UnsubscribeOnOpened(ResetTimer);
        _boosterPopup.Popup.UnsubscribeOnClosed(HideWithDelay);
        _boosterPopup.UnsubscribeOnRewarded(ApplyBooster);
    }

    private void Start()
    {
        _button.transform.position = _hideButtonPoint.position;
        PlayPulsate();
        Load();
    }

    private void Load()
    {
        if (YandexGame.savesData.TutorialDone)
            ShowRandomBooster();
        else
            TutorialSystem.TutorialCompleted += ShowRandomBooster;
    }

    private void ShowRandomBooster()
    {
        var newType = _type;
        var allTypes = Enum.GetValues(typeof(BoosterType));
        while (newType == _type)
            newType = (BoosterType)allTypes.GetValue(UnityEngine.Random.Range(0, allTypes.Length));
        _type = newType;
        var data = GameData.Instanse.GetBoosterData(newType);
        _icon.sprite = data.Sprite;
        _duration = data.Duration;
        _nameText.text = Translation.GetBoosterName(newType);
        ShowWithDelay();
    }

    private void ShowWithDelay()
    {
        if (_isShowing || !_button.interactable)
            return;

        _showHideTween?.Kill();
        _showHideTween = DOVirtual.DelayedCall(GameData.Instanse.BoosterShowingDelay, () =>
        {
            Show();
            HideWithDelay();
        });
    }

    private void HideWithDelay()
    {
        if (!_isShowing || !_button.interactable)
            return;

        _showHideTween?.Kill();
        _showHideTween = DOVirtual.DelayedCall(GameData.Instanse.BoosterHidingDelay, () => Hide(ShowRandomBooster));
    }

    private void Show()
    {
        _button.transform.DOMoveX(_showButtonPoint.position.x, _moveDuration).SetEase(_ease);
        _isShowing = true;
    }

    private void Hide(Action onComplete = null)
    {
        _button.transform.DOMoveX(_hideButtonPoint.position.x, _moveDuration).SetEase(_ease)
            .OnComplete(() => onComplete?.Invoke());
        _isShowing = false;
    }

    private void ResetTimer()
    {
        _showHideTween?.Kill();
    }

    private void ApplyBooster()
    {
        _button.interactable = false;
        _pulsateTween?.Kill();
        Action onBoosterComplete = null;
        switch (_type)
        {
            case BoosterType.DoubleMovementSpeed:
                GameData.Instanse.PlayerMovingSpeedMultiplier = 2.0f;
                onBoosterComplete = () => GameData.Instanse.PlayerMovingSpeedMultiplier = 1.0f;
                break;
            case BoosterType.DoubleItemPrices:
                GameData.Instanse.PriceMultiplier = 2.0f;
                onBoosterComplete = () => GameData.Instanse.PriceMultiplier = 1.0f;
                break;
            case BoosterType.DoubleActionSpeed:
                GameData.Instanse.ActionSpeedMultiplier = 2.0f;
                onBoosterComplete = () => GameData.Instanse.ActionSpeedMultiplier = 1.0f;
                break;
            case BoosterType.InfinityCapacity:
                GameData.Instanse.Backpack.SetInfinity(true);
                onBoosterComplete = () => GameData.Instanse.Backpack.SetInfinity(false);
                break;
        }
        StartCoroutine(ProcessTimer(onBoosterComplete));
    }

    private IEnumerator ProcessTimer(Action onBoosterComplete)
    {
        var currentTime = _duration + 1;
        var wait = new WaitForSeconds(1.0f);
        while (currentTime > 0)
        {
            SetTimerText(--currentTime);
            yield return wait;
        }
        onBoosterComplete?.Invoke();
        Hide(() =>
        {
            _button.interactable = true;
            PlayPulsate();
            ShowRandomBooster();
        });
    }

    private void SetTimerText(int seconds) => _nameText.text = TimeSpan.FromSeconds(seconds).ToString("mm\\:ss");

    private void OnButtonPressed()
    {
        AudioManager.Instanse.Play(AudioType.Tap);
        _boosterPopup.Show(_nameText.text, Translation.GetBoosterDescription(_type), _duration, _icon.sprite);
    }

    private void PlayPulsate()
    {
        _pulsateTween?.Kill();
        _button.transform.localScale = new Vector3(0.98f, 0.98f, 0.98f);
        _pulsateTween = DOTween.Sequence()
            .Append(_button.transform.DOScale(1.02f, 0.5f))
            .Append(_button.transform.DOScale(0.98f, 0.5f))
            .SetLoops(-1)
            .Play();
    }
}
