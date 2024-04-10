using DG.Tweening;
using TMPro;
using UnityEngine;

public class QuickMessage : MonoBehaviour
{
    [SerializeField] private float _animationDuration;
    [SerializeField] private Color _positiveColor;
    [SerializeField] private Color _negativeColor;
    [SerializeField] private TMP_Text _text;

    private void Awake()
    {
        _text.transform.localScale = Vector3.zero;
        _text.gameObject.SetActive(true);
    }

    private void OnEnable()
    {
        HumanAI.GShowQuickMessage += Process;
        Lootable.GShowQuickMessage += Process;
        PlayerLevelController.ShowQuickMessage += Process;
        BackpackController.ShowQuickMessage += Process;
        DogAI.GShowQuickMessage += Process;
        Cheats.GShowQuickMessage += Process;
        Chest.GShowQuickMessage += Process;
    }

    private void OnDisable()
    {
        HumanAI.GShowQuickMessage -= Process;
        Lootable.GShowQuickMessage -= Process;
        PlayerLevelController.ShowQuickMessage -= Process;
        BackpackController.ShowQuickMessage -= Process;
        DogAI.GShowQuickMessage -= Process;
        Cheats.GShowQuickMessage -= Process;
        Chest.GShowQuickMessage -= Process;
    }

    private void Process(Data data)
    {
        _text.text = data.Message;
        _text.color = data.IsNegative ? _negativeColor : _positiveColor;
        _text.transform.DOScale(Vector3.one, _animationDuration);
        DOVirtual.DelayedCall(data.Delay, () => _text.transform.DOScale(Vector3.zero, _animationDuration));
    }

    public struct Data
    {
        public string Message { get; }
        public float Delay { get; }
        public bool IsNegative { get; }

        public Data(string message, float delay, bool isNegative)
        {
            Message = message;
            Delay = delay;
            IsNegative = isNegative;
        }
    }
}
