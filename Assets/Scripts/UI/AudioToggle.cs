using UnityEngine;
using UnityEngine.UI;
using YG;

public class AudioToggle : MonoBehaviour
{
    [SerializeField] private GameObject _audioOn;
    [SerializeField] private GameObject _audioOff;
    [SerializeField] private Toggle _toggle;

    private void Awake()
    {
        _toggle.onValueChanged.AddListener(OnValueChanged);
    }

    private void Start()
    {
        Load();
    }

    private void Load()
    {
        _toggle.isOn = YandexGame.savesData.MusicEnabled;
        Toggle(YandexGame.savesData.MusicEnabled);
    }

    private void OnValueChanged(bool value)
    {
        Toggle(value);
        SaveLoad.SaveMusicEnabledBoolean(value);
    }

    private void Toggle(bool value)
    {
        _audioOn.SetActive(value);
        _audioOff.SetActive(!value);
        if (value)
            AudioManager.Instanse.PlayMusic(AudioType.MusicTheme);
        else
            AudioManager.Instanse.StopMusic();
    }
}
