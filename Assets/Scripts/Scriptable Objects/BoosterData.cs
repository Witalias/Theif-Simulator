using UnityEngine;

[CreateAssetMenu(fileName = "Booster", menuName = "Scriptable Objects/Booster Data", order = 1)]
public class BoosterData : ScriptableObject
{
    [SerializeField] private BoosterType _type;
    [SerializeField] private int _duration;
    [SerializeField] private Sprite _sprite;

    public BoosterType Type => _type;
    public int Duration => _duration;
    public Sprite Sprite => _sprite;
}
