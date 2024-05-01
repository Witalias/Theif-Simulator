using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaleSlot : MonoBehaviour
{
    [SerializeField] private Color _rewardColor;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _countText;
    [SerializeField] private TMP_Text _rewardText;
    [SerializeField] private TMP_Text _oldRewardText;
    [SerializeField] private GameObject _oldRewardContainer;
    [SerializeField] private Image _icon;
    [SerializeField] private Button _sellButton;

    private bool _initialized;
    private ResourceType _type;
    private int _totalReward;

    private int Count => GameData.Instanse.Backpack.GetResourceCount(_type);

    public void Initialize(ResourceType type)
    {
        _type = type;
        _titleText.text = Translation.GetResourceName(type);
        _icon.sprite = GameData.Instanse.GetResourceSprite(type);
        _sellButton.onClick.AddListener(Sell);
        _initialized = true;
    }

    public void Refresh()
    {
        if (!_initialized)
            return;

        _countText.text = Count.ToString();

        var totalPrice = GameData.Instanse.GetResourceTotalPrice(_type, out var basePrice);
        var baseReward = Count * basePrice;
        _totalReward = Count * totalPrice;
        _oldRewardContainer.SetActive(baseReward < _totalReward);
        _oldRewardText.text = baseReward.ToString();
        _rewardText.text = $"{Translation.GetRewardName()}: <color=#{ColorUtility.ToHtmlStringRGB(_rewardColor)}>{_totalReward}</color> <sprite index=0>";

        _sellButton.interactable = _totalReward > 0;
    }

    private void Sell()
    {
        if (!_initialized)
            return;

        TaskManager.Instance.ProcessTask(TaskType.SellItems, GameData.Instanse.Backpack.GetResourceCount(_type));
        TaskManager.Instance.ProcessTask(TaskType.TutorialSellItems, 1);
        TaskManager.Instance.ProcessTask(TaskType.SellCertainItems, _type, GameData.Instanse.Backpack.GetResourceCount(_type));
        GameData.Instanse.Backpack.ClearResource(_type);
        GameData.Instanse.AddSoldItemsCount(Count);
        GameData.Instanse.AddMoney(_totalReward);
        AudioManager.Instanse.Play(AudioType.GetMoney);
        Refresh();
    }
}
