using System;
using YG;

public class PlayerLevelController
{
    public static event Action<int> GNewLevelReached;
    public static event Action<QuickMessage.Data> ShowQuickMessage;

    private readonly XPBar _xpBar;
    private int _xpRequirenment;
    private int _xpAmount;
    private bool _isMax;

    public int Level { get; private set; } = 1;

    public PlayerLevelController(XPBar xpBar)
    {
        _xpBar = xpBar;
        if (SaveLoad.HasLevelSave)
        {
            Level = YandexGame.savesData.Level;
            _xpAmount = YandexGame.savesData.CurrentXP;
            GNewLevelReached?.Invoke(Level);
        }
        ReadXPRequirenment();
        _xpBar.SetLevel(Level);
        UpdateXPBar();
    }

    public void AddXP(int value)
    {
        if (!_isMax)
        {
            _xpAmount += value;
            if (_xpAmount >= _xpRequirenment)
            {
                _xpAmount -= _xpRequirenment;
                NextLevel();
            }
            UpdateXPBar();
            SaveLoad.SaveLevel(Level, _xpAmount);
        }
        TaskManager.Instance.ProcessTask(TaskType.EarnXP, value);
    }

    public void AddXPToNextLevel()
    {
        AddXP(_xpRequirenment - _xpAmount);
    }

    private void NextLevel()
    {
        AudioManager.Instanse.Play(AudioType.NewLevel);
        _xpBar.SetLevel(++Level);
        _xpBar.ActiveConfetti();
        ReadXPRequirenment();
        ShowQuickMessage?.Invoke(new($"{Translation.GetNewLevelName()}!", 3.0f, false));
        GNewLevelReached?.Invoke(Level);
        MetricaSender.PlayerLevel(Level);
    }

    private void UpdateXPBar()
    {
        if (!_isMax)
            _xpBar.SetProgress(_xpAmount, _xpRequirenment);
    }

    private void ReadXPRequirenment()
    {
        var requirenment = GameData.Instanse.GetXPRequirenment(Level);
        if (requirenment < 0)
        {
            _isMax = true;
            _xpRequirenment = int.MaxValue;
            _xpBar.SetMaxLevelState();
        }
        else
        {
            _xpRequirenment = requirenment;
        }
    }
}
