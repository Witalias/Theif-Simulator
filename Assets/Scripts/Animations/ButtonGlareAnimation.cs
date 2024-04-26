using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ButtonGlareAnimation : MonoBehaviour
{
    [SerializeField] private float _duration = 0.5f;
    [SerializeField] private float _delay = 2.0f;
    [SerializeField] private Button _button;
    [SerializeField] private RectTransform _glare;

    private RectTransform _buttonRect;

    private void Awake()
    {
        _buttonRect = _button.GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        StartCoroutine(ProcessGlare());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void Start()
    {
        ResetPosition();
    }

    private void ResetPosition()
    {
        _glare.anchoredPosition = new Vector2(-_glare.rect.width / 2.0f, 0.0f);
    }

    private void Play()
    {
        ResetPosition();
        _glare.DOAnchorPosX(_buttonRect.rect.width + _glare.rect.width, _duration).SetEase(Ease.Linear);
    }

    private IEnumerator ProcessGlare()
    {
        var wait = new WaitForSeconds(_delay);
        while (true)
        {
            if (_button.interactable)
                Play();
            yield return wait;
        }
    }
}
