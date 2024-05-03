using UnityEngine;
using UnityEngine.UI;

public class OpenPopupButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private OpenClosePopup _popup;
    [SerializeField] private GameObject _attention;

    private void Awake()
    {
        _button.onClick.AddListener(OnPressed);
    }

    private void OnEnable()
    {
        if (_attention != null)
            _popup.SubscribeOnAttentionEvent(PayAttention);
    }

    private void OnDisable()
    {
        if (_attention != null)
            _popup.UnsubscribeOnAttentionEvent(PayAttention);
    }

    private void OnPressed()
    {
        AudioManager.Instanse.Play(AudioType.Tap);
        if (_attention != null) _attention.SetActive(false);
        _popup.Open();
    }

    private void PayAttention()
    {
        _attention.SetActive(true);
    }
}
