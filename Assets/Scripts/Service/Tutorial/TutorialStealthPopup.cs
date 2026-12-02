using UnityEngine;
using UnityEngine.UI;
using YG;

public class TutorialStealthPopup : MonoBehaviour
{
    [SerializeField] private Image _phone;
    [SerializeField] private Sprite _wasd;

    private void Start()
    {
        var isDesktop = false;
#if YG_PLUGIN_YANDEX_GAME
        isDesktop = YandexGame.EnvironmentData.isDesktop;
#elif UNITY_STANDALONE
        isDesktop = true;
#endif

        if (isDesktop)
            _phone.sprite = _wasd;
    }
}
