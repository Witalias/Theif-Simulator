using UnityEngine;

[RequireComponent(typeof(TriggerZone))]
public class SavePositionZone : MonoBehaviour
{
    public static SavePositionZone LastTriggeredZone;
    private TriggerZone _triggerZone;

    private void Awake()
    {
        _triggerZone = GetComponent<TriggerZone>();
    }

    private void OnEnable()
    {
        _triggerZone.SubscribeOnEnter(Save);
    }

    private void OnDisable()
    {
        _triggerZone.UnsubscribeOnEnter(Save);
    }

    private void Save(MovementController player)
    {
        if (this != LastTriggeredZone)
        {
            SaveLoad.SavePlayerPosition(player.transform.position);
            LastTriggeredZone = this;
        }
    }
}
