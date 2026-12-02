using UnityEngine;
using YG;

public class TutorialControls : MonoBehaviour
{
    [SerializeField] private GameObject _mobileControls;
    [SerializeField] private GameObject _desktopControls;

    private void Awake()
    {
        var isDesktop = false;
#if YG_PLUGIN_YANDEX_GAME
        isDesktop = YandexGame.EnvironmentData.isDesktop;
#elif UNITY_STANDALONE
        isDesktop = true;
#endif
        _desktopControls.SetActive(isDesktop);
        _mobileControls.SetActive(!isDesktop);
    }
}
