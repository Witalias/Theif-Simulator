using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Door : MonoBehaviour, IIdentifiable
{
    [Serializable]
    public class SavedData
    {
        public int ID;
        public bool IsLocked;
    }

    private const string ANIMATOR_OPEN_BOOLEAN = "Open";
    private const string ANIMATOR_BACK_SIDE_BOOLEAN = "Back Side";

    public static event Action<float, Action, Action, float> GShowTapActionWithSound;
    public static event Action<int> GPlayResourceAnimationXp;
    public static event Action GHacked;

    [SerializeField] private float _hackingTime = 10f;
    [SerializeField] private bool _openBackSide;
    [SerializeField] private bool _lockable = true;
    [SerializeField] private Animator _animator;
    [SerializeField] private BoxCollider _collider;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private GameObject _hackingArea;
    [SerializeField] private GameObject _appearHackingZoneTrigger;
    [SerializeField] private GameObject _timerContainer;
    [SerializeField] private TMP_Text _buildingLevelText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private Button _speedUpTimerButton;
    [SerializeField] private UIBar _progressBar;
    [SerializeField] private GameObject _barIcon;
    [SerializeField] private CanvasGroup _buildingLevelPanel;
    [SerializeField] private TriggerZone _doorTriggerZone;
    [SerializeField] private TriggerZone _infoTriggerZone;

    private event Action OnSpeedUpTimerButtonPressed;
    private readonly SavedData _savedData = new();
    private bool _triggered;
    private bool _isHacking;
    private bool _hacked;

    public int ID { get; set; }

    private void Awake()
    {
        _speedUpTimerButton.onClick.AddListener(OnSpeedUpTimerButtonClick);
        _timerContainer.SetActive(false);
    }

    private void OnEnable()
    {
        _doorTriggerZone.SubscribeOnStay(OnPlayerStay);
        _doorTriggerZone.SubscribeOnExit(Close);
        _infoTriggerZone.SubscribeOnEnter(ShowBuildingInfo);
        _infoTriggerZone.SubscribeOnExit(HideBuildingInfo);
    }

    private void OnDisable()
    {
        _doorTriggerZone.UnsubscribeOnStay(OnPlayerStay);
        _doorTriggerZone.UnsubscribeOnExit(Close);
        _infoTriggerZone.UnsubscribeOnEnter(ShowBuildingInfo);
        _infoTriggerZone.UnsubscribeOnExit(HideBuildingInfo);
    }

    private void Start()
    {
        _animator.SetBool(ANIMATOR_BACK_SIDE_BOOLEAN, _openBackSide);
        _buildingLevelPanel.alpha = 0.0f;

        if (!_lockable)
        {
            _appearHackingZoneTrigger.SetActive(false);
            _hackingArea.SetActive(false);
        }
    }

    public SavedData Save()
    {
        _savedData.ID = ID;
        _savedData.IsLocked = !_hacked;
        return _savedData;
    }

    public void Load(SavedData data)
    {
        Lock(data.IsLocked);
    }

    public void SubscribeOnSpeedUpTimerButtonPressed(Action action) => OnSpeedUpTimerButtonPressed += action;

    public void UnsubscribeOnSpeedUpTimerButtonPressed(Action action) => OnSpeedUpTimerButtonPressed -= action;

    public void OnPlayerStay(MovementController player)
    {
        if (_triggered || player == null || player.Busy)
            return;

        if (!_hacked && _lockable)
        {
            if (!_isHacking && !player.IsRunning && !player.Noticed)
            {
                Hack(player);
                SetActiveBuildingLevelPanel(false);
            }
            _hackingArea.SetActive(!_isHacking);
            return;
        }
        Open();
    }

    public void Close(MovementController _)
    {
        if (!_triggered)
            return;

        SetState(false);
    }

    public void Open()
    {
        if (_triggered)
            return;

        SetState(true);
    }

    public void ShowBuildingInfo(MovementController _)
    {
        SetActiveBuildingLevelPanel(true);
    }

    public void HideBuildingInfo(MovementController _)
    {
        SetActiveBuildingLevelPanel(false);
    }

    public void Lock(bool value)
    {
        if (!_lockable)
            return;

        _hacked = !value;
        _appearHackingZoneTrigger.SetActive(value);

        if (!value)
            _hackingArea.SetActive(false);
    }

    public void SetBuildingLevel(int level) => _buildingLevelText.text = $"{Translation.GetLevelNameAbbreviated()} {level}";

    public void SetTimerText(int seconds)
    {
        if (!_timerContainer.activeSelf)
            _timerContainer.SetActive(true);

        _timerText.text = TimeSpan.FromSeconds(seconds).ToString("mm\\:ss");

        if (seconds <= 0)
            _timerContainer.SetActive(false);
    }

    public void SetProgressBarValue(int value, int maxValue, string text = null)
    {
        if (!_buildingLevelPanel.gameObject.activeInHierarchy)
            return;

        _progressBar.SetValue(value, maxValue);
        _progressBar.SetText(text);
        _barIcon.SetActive(text == null);
    }

    private void Hack(MovementController player)
    {
        _isHacking = true;
        player.CanHide(false);
        player.RotateTowards(_appearHackingZoneTrigger.transform.position);
        AudioManager.Instanse.PlayLoop(AudioType.Hack);
        void ActionDone()
        {
            Lock(false);
            player.CanHide(true);
            _isHacking = false;
            var xp = GameData.Instanse.HackingXPReward;
            GameData.Instanse.PlayerLevel.AddXP(xp);
            GPlayResourceAnimationXp?.Invoke(xp);
            TaskManager.Instance.ProcessTask(TaskType.HackHouse, 1);
            TaskManager.Instance.ProcessTask(TaskType.TutorialCrackDoors, 1);
            GHacked?.Invoke();
        }
        void ActionAbort()
        {
            player.CanHide(true);
            _isHacking = false;
        }
        GShowTapActionWithSound?.Invoke(_hackingTime, ActionDone, ActionAbort, 0f);
    }

    private void SetState(bool open)
    {
        _triggered = open;
        _collider.enabled = !open;
        _animator.SetBool(ANIMATOR_OPEN_BOOLEAN, open);
        AudioManager.Instanse.PlayOneStream(open ? AudioType.DoorOpen : AudioType.DoorClose, _audioSource);
    }

    private Tween _buildingLevelPanelTween;
    private void SetActiveBuildingLevelPanel(bool value)
    {
        if (value)
            _buildingLevelPanel.gameObject.SetActive(true);
        _buildingLevelPanelTween?.Kill();
        _buildingLevelPanelTween = _buildingLevelPanel.DOFade(value ? 0.8f : 0.0f, 0.5f).OnComplete(() =>
        {
            if (!value)
                _buildingLevelPanel.gameObject.SetActive(false);
        });
    }

    private void OnSpeedUpTimerButtonClick()
    {
        AdManager.Instance.ShowReward(() => OnSpeedUpTimerButtonPressed?.Invoke());
    }
}
