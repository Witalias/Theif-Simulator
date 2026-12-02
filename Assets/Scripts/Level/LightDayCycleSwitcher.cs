using DG.Tweening;
using UnityEngine;
using YG;

[RequireComponent(typeof(Light))]
public class LightDayCycleSwitcher : MonoBehaviour
{
    private readonly Vector2 _delayGap = new(0.0f, 5.0f);
    private Light _light;

    private void Awake()
    {
        _light = GetComponent<Light>();
    }

    private void OnEnable()
    {
        DayCycle.GPhaseChanged += Switch;
    }

    private void OnDisable()
    {
        DayCycle.GPhaseChanged -= Switch;
    }

    private void Start()
    {
        if (!SaveLoad.TutorialDone)
            Switch(DayCycleType.Day);
    }

    private void Switch(DayCycleType dayCycleType)
    {
        DOVirtual.DelayedCall(Randomizator.GetRandomValue(_delayGap),
            () => _light.enabled = dayCycleType is DayCycleType.Night);
    }
}
