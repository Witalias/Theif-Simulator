using System;
using UnityEngine;

public class Chest : MonoBehaviour, IIdentifiable
{
    [SerializeField] private int _moneyAnount;
    [SerializeField] private int _xpAmount;

    public int ID { get; set; }

    public static event Action<QuickMessage.Data> GShowQuickMessage;
    public static event Action<ResourceType, int, int, int> GPlayResourceAnimation;
    public static event Action<int> GChestCollected;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<MovementController>(out _))
        {
            GameData.Instanse.AddMoney(_moneyAnount);
            GameData.Instanse.PlayerLevel.AddXP(_xpAmount);
            AudioManager.Instanse.Play(AudioType.Fanfare, null, false, 0.5f);
            AudioManager.Instanse.Play(AudioType.GetMoney);
            MetricaSender.Secret(gameObject.name);
            GPlayResourceAnimation?.Invoke(ResourceType.Bottle, 0, _xpAmount, _moneyAnount);
            GChestCollected?.Invoke(ID);
            GShowQuickMessage?.Invoke(new($"{Translation.GetSecretName()}:" +
                $"\n{GameData.Instanse.TotalSecretsFounded} / {GameData.Instanse.MaxSecretsCount}", 4.0f, false));
            Destroy(gameObject);
        }
    }
}
