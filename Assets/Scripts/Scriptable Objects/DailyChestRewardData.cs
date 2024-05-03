using UnityEngine;

[CreateAssetMenu(fileName = "Reward", menuName = "Scriptable Objects/Daily Chest Reward Data", order = 1)]
public class DailyChestRewardData : ScriptableObject
{
    [SerializeField] private int _money;
    [SerializeField] private int _xp;

    public int Money => _money;
    public int Xp => _xp;
}
