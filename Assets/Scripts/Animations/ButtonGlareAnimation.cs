using DG.Tweening;
using System.Collections;
using UnityEngine;

public class ButtonGlareAnimation : MonoBehaviour
{
    [SerializeField] private float _duration = 0.5f;
    [SerializeField] private float _delay = 1.5f;
    [SerializeField] private RectTransform _button;
    [SerializeField] private RectTransform _glare;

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
        _glare.DOAnchorPosX(_button.rect.width + _glare.rect.width, _duration).SetEase(Ease.Linear);
    }

    private IEnumerator ProcessGlare()
    {
        var wait = new WaitForSeconds(_delay);
        while (true)
        {
            Play();
            yield return wait;
        }
    }
}
