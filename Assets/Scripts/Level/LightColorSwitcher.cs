using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightColorSwitcher : MonoBehaviour
{
    [SerializeField] private Vector2 _delayGap;
    [SerializeField] private Color[] _colors;

    private Light _light;

    private void Awake()
    {
        _light = GetComponent<Light>();
    }

    private void Start()
    {
        StartCoroutine(Switch());
    }

    private IEnumerator Switch()
    {
        if (_colors.Length == 0)
            yield break;

        var wait = new WaitForSeconds(Randomizator.GetRandomValue(_delayGap));
        for (var i = 0; ; i++)
        {
            if (i == _colors.Length)
                i = 0;

            _light.color = _colors[i];
            yield return wait;
        }
    }
}
