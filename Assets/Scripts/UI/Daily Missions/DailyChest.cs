using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DailyChest : MonoBehaviour, IPointerExitHandler
{
    [SerializeField] private DailyChestRewardData _data;
    [SerializeField] private Image _image;
    [SerializeField] private Button _button;
    [SerializeField] private Animation _animation;
    [SerializeField] private Sprite _openChestSprite;
    [SerializeField] private Sprite _closeChestSprite;
    [SerializeField] private CanvasGroup _rewardPanel;
    [SerializeField] private GameObject _moneySlot;
    [SerializeField] private GameObject _xpSlot;
    [SerializeField] private TMP_Text _moneyValueText;
    [SerializeField] private TMP_Text _xpValueText;

    public static event Action<ResourceType, int, int, int> GPlayResourceAnimation;
    private event Action OnRewardReceived;

    private bool _canTake;
    private Tween _rewardPanelTween;
    private Vector3 _defaultRewardPanelPosition;

    public bool IsTaken => !_canTake && !_button.interactable;

    private void Awake()
    {
        _button.onClick.AddListener(OnButtonPressed);
        _defaultRewardPanelPosition = _rewardPanel.transform.localPosition;
        _moneySlot.SetActive(_data.Money > 0);
        _xpSlot.SetActive(_data.Xp > 0);
        _moneyValueText.text = _data.Money.ToString();
        _xpValueText.text = _data.Xp.ToString();
    }

    private void OnEnable()
    {
        if (_canTake)
            _animation.Play();
    }

    private void Start()
    {
        _rewardPanel.alpha = 0.0f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HideRewardPanel();
    }

    public void SetAvailable(bool value)
    {
        _canTake = value;
        if (value)
        {
            _animation.Play();
        }
        else
        {
            _image.sprite = _closeChestSprite;
            _button.interactable = true;
            _animation.Stop();
        }
    }

    public void Open()
    {
        _canTake = false;
        _button.interactable = false;
        _image.sprite = _openChestSprite;
    }

    public void SubscribeOnRewardReceived(Action action) => OnRewardReceived += action;

    public void UnsubscribeOnRewardReceived(Action action) => OnRewardReceived -= action;

    private void OnButtonPressed()
    {
        if (_canTake)
        {
            Open();
            _animation.Stop();
            _image.transform.rotation = Quaternion.identity;
            AudioManager.Instanse.Play(AudioType.TaskCompleted);
            GameData.Instanse.AddMoney(_data.Money);
            GameData.Instanse.PlayerLevel.AddXP(_data.Xp);
            GPlayResourceAnimation?.Invoke(ResourceType.Bottle, 0, _data.Xp, _data.Money);
            OnRewardReceived?.Invoke();
        }
        else if (_button.interactable)
        {
            ShowRewardPanel();
        }
    }

    private void ShowRewardPanel()
    {
        if (_rewardPanel.alpha < 0.01f)
        {
            _rewardPanel.transform.localPosition = new Vector3(_defaultRewardPanelPosition.x, _defaultRewardPanelPosition.y - 15.0f, _defaultRewardPanelPosition.z);
            _rewardPanelTween?.Kill();
            _rewardPanelTween = DOTween.Sequence()
                .Append(_rewardPanel.DOFade(1.0f, 0.5f))
                .Insert(0, _rewardPanel.transform.DOLocalMoveY(_defaultRewardPanelPosition.y, 0.5f))
                .Play();
        }
    }

    private void HideRewardPanel()
    {
        if (_rewardPanel.alpha > 0.01f)
        {
            _rewardPanelTween?.Kill();
            _rewardPanelTween = DOTween.Sequence()
                .Append(_rewardPanel.DOFade(0.0f, 0.5f))
                .Insert(0, _rewardPanel.transform.DOLocalMoveY(_defaultRewardPanelPosition.y - 15.0f, 0.5f))
                .Play();
        }
    }
}
