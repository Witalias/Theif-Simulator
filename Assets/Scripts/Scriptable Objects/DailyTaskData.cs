using UnityEngine;

[CreateAssetMenu(fileName = "Daily Task", menuName = "Scriptable Objects/Daily Task Data", order = 1)]
public class DailyTaskData : ScriptableObject
{
    [SerializeField] private TaskType _type;
    [SerializeField] private int _requirenment;
    [SerializeField] private int _reward;

    public TaskType Type => _type;
    public int Requirenment => _requirenment;
    public int Reward => _reward;
}
