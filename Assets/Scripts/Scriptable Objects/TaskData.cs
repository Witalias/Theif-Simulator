using UnityEngine;

[CreateAssetMenu(fileName = "Task", menuName = "Scriptable Objects/Task Data", order = 1)]
public class TaskData : ScriptableObject
{
    [SerializeField] private TaskType _type;
    [SerializeField] private int _defaultRequirenment;
    [SerializeField] private int _defaultRewardMoney;
    [SerializeField] private int _defaultRewardXP;
    [SerializeField] private float _requirenmentMultiplier;
    [SerializeField] private float _rewardMoneyMultiplier;
    [SerializeField] private float _rewardXPMultiplier;
    [SerializeField] private Sprite _icon;

    public TaskType Type => _type;
    public int DefaultRequirenment => _defaultRequirenment;
    public int DefaultRewardMoney => _defaultRewardMoney;
    public int DefaultRewardXP => _defaultRewardXP;
    public float RequirenmentMultiplier => _requirenmentMultiplier;
    public float RewardMoneyMultiplier => _rewardMoneyMultiplier;
    public float RewardXPMultiplier => _rewardXPMultiplier;
    public Sprite Icon => _icon;
}
