using DG.Tweening;
using UnityEngine;

public class ShowHideUIOnTrigger : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TriggerZone _triggerZone;

    private Tween _currentTween;

    private void Start()
    {
        _canvasGroup.alpha = 0.0f;
    }

    private void OnEnable()
    {
        _triggerZone.SubscribeOnEnter(Show);
        _triggerZone.SubscribeOnExit(Hide);
    }

    private void OnDisable()
    {
        _triggerZone.UnsubscribeOnEnter(Show);
        _triggerZone.UnsubscribeOnExit(Hide);
    }

    public void Show(MovementController _)
    {
        _canvasGroup.gameObject.SetActive(true);
        _currentTween?.Kill();
        _currentTween = _canvasGroup.DOFade(1.0f, 0.5f);
    }

    public void Hide(MovementController _)
    {
        _currentTween?.Kill();
        _currentTween = _canvasGroup.DOFade(0.0f, 0.5f)
            .OnComplete(() => _canvasGroup.gameObject.SetActive(false));
    }
}
