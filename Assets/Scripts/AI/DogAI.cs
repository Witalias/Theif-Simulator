using DG.Tweening;
using System;
using UnityEngine;

public class DogAI : Pathfinder
{
    public static event Action<QuickMessage.Data> GShowQuickMessage;

    [SerializeField] private float _caughtDuration;
    [SerializeField] private ActivityPhase _activityTime;
    [SerializeField] private VisibilitySlider _visibilityArea;
    [SerializeField] private TriggerZone _walkableArea;
    [SerializeField] private GameObject _mesh;
    [SerializeField] private ParticleSystem _dustParticle;
    [SerializeField] private GameObject _ZZZParticle;
    [SerializeField] private MovableAnimatorController _animatorController;
    [SerializeField] private Rigidbody _rigidbody;

    private Tween _currentTween;
    private MovementController _player;
    private Vector3 _dustPosition;
    private float _defaultVisibilityIncreaseSpeed;
    private bool _isWatching = true;
    private bool _isGoingToHouse;
    private bool _isGoingSleep;
    private bool _isSleeping;
    private bool _lockedControls;

    private bool Followed => _player != null;

    private void Awake()
    {
        transform.position = _visibilityArea.EntrancePoint.position;
        _dustPosition = _dustParticle.transform.localPosition;
        _defaultVisibilityIncreaseSpeed = _visibilityArea.IncreaseSpeed;
        _mesh.SetActive(false);
    }

    private void OnEnable()
    {
        _visibilityArea.SubscribeOnBarFilled(ShowAndRun);
        _walkableArea.SubscribeOnEnter(OnPlayerEnterWalkableTrigger);
        _walkableArea.SubscribeOnExit(OnPlayerExitWalkableTrigger);

        if (_activityTime is not ActivityPhase.Always)
            DayCycle.GPhaseChanged += CheckActivity;
    }

    private void OnDisable()
    {
        _visibilityArea.UnsubscribeOnBarFilled(ShowAndRun);
        _walkableArea.UnsubscribeOnEnter(OnPlayerEnterWalkableTrigger);
        _walkableArea.UnsubscribeOnExit(OnPlayerExitWalkableTrigger);

        if (_activityTime is not ActivityPhase.Always)
            DayCycle.GPhaseChanged -= CheckActivity;
    }

    private void Start()
    {
        if (_activityTime is not ActivityPhase.Never)
            _visibilityArea.SetLockBar(false);

        if (_activityTime is not ActivityPhase.Always)
            CheckActivity(DayCycle.Instance.CurrentPhase);
    }

    protected override void FixedUpdate()
    {
        TryFollow();
        base.FixedUpdate();
    }

    public void Catch(MovementController player)
    {
        if (_isWatching)
            return;

        Stop();
        player.Caught(_caughtDuration);
        var targetAngle = Quaternion.LookRotation(player.transform.position - transform.position).eulerAngles;
        transform.DORotate(new Vector3(0.0f, targetAngle.y, 0.0f), 0.5f);
        _lockedControls = true;
        _rigidbody.isKinematic = true;
        DOVirtual.DelayedCall(_caughtDuration, () => _lockedControls = false);
    }

    protected override void GoTo(Vector3 position)
    {
        base.GoTo(position);
        if (!Followed)
            _animatorController.WalkBoolean(true);
        else
            _animatorController.RunBoolean(true);
    }

    protected override void Stop()
    {
        base.Stop();
        _animatorController.WalkBoolean(false);
        _animatorController.RunBoolean(false);

        if (_isGoingToHouse)
        {
            Hide();
            if (_isGoingSleep)
            {
                _isGoingSleep = false;
                SetSleepState(true);
            }
        }
    }

    private void OnPlayerEnterWalkableTrigger(MovementController player)
    {
        _player = player;
        if (_isWatching)
            return;

        _currentTween.Kill();
        _isGoingToHouse = false;
        Stop();
    }

    private void OnPlayerExitWalkableTrigger(MovementController player)
    {
        _player = null;
        if (_isWatching && _lockedControls)
            return;

        Stop();
        _currentTween.Kill();
        _currentTween = DOVirtual.DelayedCall(2.0f, GoToHouse);
    }

    private void ShowAndRun()
    {
        _mesh.SetActive(true);
        PlayDustParticle();
        _ZZZParticle.SetActive(false);
        AudioManager.Instanse.Play(AudioType.DogBarking);
        GShowQuickMessage?.Invoke(new($"{Translation.GetAngryDogName()}!", 1.0f, true));
        _lockedControls = false;
        _rigidbody.isKinematic = false;
        _currentTween = DOVirtual.DelayedCall(0.5f, () => _isWatching = false);
    }

    private void Hide()
    {
        _isGoingToHouse = false;
        _isWatching = true;
        _lockedControls = true;
        _rigidbody.isKinematic = true;
        _mesh.SetActive(false);
        _ZZZParticle.SetActive(_isSleeping);
        //if (!_isGoingSleep)
        _visibilityArea.SetLockBar(false);
        _visibilityArea.DecreaseImmediately();
        PlayDustParticle();
    }

    private void GoToHouse()
    {
        if (_lockedControls)
            return;

        GoTo(_visibilityArea.EntrancePoint.position);
        _isGoingToHouse = true;
    }

    private bool TryFollow()
    {
        if (_isWatching || !Followed || _lockedControls)
            return false;

        GoTo(_player.transform.position);
        return true;
    }

    private void CheckActivity(DayCycleType dayPhase)
    {
        if (_activityTime is ActivityPhase.Always ||
            (dayPhase is DayCycleType.Day && _activityTime is ActivityPhase.Day) ||
            (dayPhase is DayCycleType.Night && _activityTime is ActivityPhase.Night))
        {
            _isGoingSleep = false;
            SetSleepState(false);
        }
        else
        {
            if (_isWatching)
            {
                if (!_isSleeping)
                    SetSleepState(true);
            }
            else
            {
                _isGoingSleep = true;
            }
        }    
    }

    private void SetSleepState(bool value)
    {
        _isSleeping = value;
        _ZZZParticle.SetActive(value);
        _visibilityArea.Refresh();
        _visibilityArea.IncreaseSpeed = value ? _defaultVisibilityIncreaseSpeed : _defaultVisibilityIncreaseSpeed * 100.0f;

        if (value)
            _visibilityArea.SetActiveVisibilityBar(false);
    }

    private void PlayDustParticle()
    {
        _dustParticle.transform.parent = transform;
        _dustParticle.transform.localPosition = _dustPosition;
        _dustParticle.transform.parent = transform.parent;
        _dustParticle.Play();
    }
}
