using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskPanel : MonoBehaviour
{
    [SerializeField] private float _animationDuration;
    [SerializeField] private Color[] _cellColors;
    [SerializeField] private Transform _panel;
    [SerializeField] private Image _itemCell;
    [SerializeField] private Image _itemIcon;
    [SerializeField] private TMP_Text _taskText;
    [SerializeField] private TMP_Text _rewardMoneyText;
    [SerializeField] private TMP_Text _rewardXPText;
    [SerializeField] private GameObject _rewardMoneyContainer;
    [SerializeField] private GameObject _rewardXPContainer;
    [SerializeField] private UIBar _progressBar;
    [SerializeField] private GameObject _rewardPanel;
    [SerializeField] private ParticleSystem _completedParticles;

    private void Awake()
    {
        _panel.gameObject.SetActive(true);
        _panel.localScale = Vector3.zero;
    }

    public void SetBarValue(int value, int maxValue) => _progressBar.SetValue(value, maxValue);

    public void Show(Sprite itemSprite, string taskText, int rewardMoney, int rewardXP, Action onComplete = null)
    {
        void Refresh()
        {
            SetItemSprite(itemSprite);
            SetTaskText(taskText);
            SetReward(rewardMoney, rewardXP);
            _rewardPanel.SetActive(rewardMoney > 0 || rewardXP > 0);
            _rewardMoneyContainer.SetActive(rewardMoney > 0);
            _rewardXPContainer.SetActive(rewardXP > 0);
        }

        if (_panel.localScale == Vector3.one)
        {
            DOTween.Sequence()
            //.Append(_panel.DOScale(1.25f, 0.5f))
            .Append(_panel.DOScale(Vector3.zero, _animationDuration))
            .AppendCallback(Refresh)
            .Append(_panel.DOScale(Vector3.one, _animationDuration))
            .SetEase(Ease.OutBack)
            .OnComplete(() => onComplete?.Invoke())
            .Play();
        }
        else
        {
            Refresh();
            _panel.DOScale(Vector3.one, _animationDuration)
                .OnComplete(() => onComplete?.Invoke());
        }
    }

    public void ActiveConfetti() => _completedParticles.Play();

    private void SetItemSprite(Sprite value)
    {
        _itemIcon.sprite = value;
        _itemCell.color = _cellColors[UnityEngine.Random.Range(0, _cellColors.Length)];
    }

    private void SetTaskText(string value) => _taskText.text = value;

    private void SetReward(int money, int xp)
    {
        _rewardMoneyText.text = $"+{money}";
        _rewardXPText.text = $"+{xp}";
    }
}
