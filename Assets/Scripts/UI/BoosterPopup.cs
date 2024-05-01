using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterPopup : MonoBehaviour
{
    [SerializeField] private OpenClosePopup _popup;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private TMP_Text _durationText;
    [SerializeField] private Image _image;
    [SerializeField] private Button _adButton;

    private event Action OnRewarded;

    public OpenClosePopup Popup => _popup;

    private void Awake()
    {
        _adButton.onClick.AddListener(OnAdButtonPressed);
    }

    public void SubscribeOnRewarded(Action action) => OnRewarded += action;

    public void UnsubscribeOnRewarded(Action action) => OnRewarded -= action;

    public void Show(string name, string description, int duration, Sprite sprite)
    {
        _titleText.text = name;
        _descriptionText.text = description;
        _durationText.text = TimeSpan.FromSeconds(duration).ToString("mm\\:ss");
        _image.sprite = sprite;
        _popup.Open();
    }

    private void OnAdButtonPressed()
    {
        AdManager.Instance.ShowReward(() =>
        {
            OnRewarded?.Invoke();
            _popup.Close();
        });
    }
}
