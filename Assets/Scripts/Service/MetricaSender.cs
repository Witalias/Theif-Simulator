#if YG_PLUGIN_YANDEX_GAME
using System.Collections.Generic;
using YG;
#endif

public static class MetricaSender
{
    public static void UnlockedArea(string name)
    {
#if YG_PLUGIN_YANDEX_GAME
        YandexMetrica.Send("UnlockedAreas", new Dictionary<string, string> { { "Открытые зоны", name } });
#endif
    }

    public static void PlayerUpgrade(UpgradeType type, int level)
    {
#if YG_PLUGIN_YANDEX_GAME
        YandexMetrica.Send("PlayerUpgrades", new Dictionary<string, string> { { "Уровни улучшений героя", $"{Translation.GetUpgradeName(type)} - Уровень: {level}" } });
#endif
    }

    public static void BuildingUpgrade(string name, int level)
    {
#if YG_PLUGIN_YANDEX_GAME
        YandexMetrica.Send("BuildingUpgrades", new Dictionary<string, string> { { "Уровни зданий", $"{name} - Уровень: {level}" } });
#endif
    }

    public static void PlayerLevel(int level)
    {
#if YG_PLUGIN_YANDEX_GAME
        YandexMetrica.Send("PlayerLevel", new Dictionary<string, string> { { "Уровни героя", level.ToString() } });
#endif
    }

    public static void TutorialStep(string name)
    {
#if YG_PLUGIN_YANDEX_GAME
        YandexMetrica.Send("TutorialSteps", new Dictionary<string, string> { { "Шаги обучения", name } });
#endif
    }

    public static void Secret(string name)
    {
#if YG_PLUGIN_YANDEX_GAME
        YandexMetrica.Send("Secrets", new Dictionary<string, string> { { "Найденные секреты", name } });
#endif
    }
}
