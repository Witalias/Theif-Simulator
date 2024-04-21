using System.Collections.Generic;
using YG;

public static class MetricaSender
{
    public static void UnlockedArea(string name)
    {
        YandexMetrica.Send("UnlockedAreas", new Dictionary<string, string> { { "Открытые зоны", name } });
    }

    public static void PlayerUpgrade(UpgradeType type, int level)
    {
        YandexMetrica.Send("PlayerUpgrades", new Dictionary<string, string> { { "Уровни улучшений героя", $"{Translation.GetUpgradeName(type)} - Уровень: {level}" } });
    }

    public static void BuildingUpgrade(string name, int level)
    {
        YandexMetrica.Send("BuildingUpgrades", new Dictionary<string, string> { { "Уровни зданий", $"{name} - Уровень: {level}" } });
    }

    public static void PlayerLevel(int level)
    {
        YandexMetrica.Send("PlayerLevel", new Dictionary<string, string> { { "Уровни героя", level.ToString() } });
    }

    public static void TutorialStep(string name)
    {
        YandexMetrica.Send("TutorialSteps", new Dictionary<string, string> { { "Шаги обучения", name } });
    }

    public static void Secret(string name)
    {
        YandexMetrica.Send("Secrets", new Dictionary<string, string> { { "Найденные секреты", name } });
    }
}
