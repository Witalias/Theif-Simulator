using DG.Tweening;
using System;
using UnityEngine;

public class DogAI : PathTrajectory
{
    public static event Action<QuickMessage.Data> GShowQuickMessage;

    [SerializeField] private float _caughtDuration;
    [SerializeField] private float _walkSpeed;
    [SerializeField] private float _runSpeed;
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
    private bool _isGoingSleep;
    private bool _isSleeping;
    private bool _lockedControls;

    private bool Followed => _player != null;

    protected override void Awake()
    {
        base.Awake();
        transform.position = _visibilityArea.EntrancePoint.position;
        _dustPosition = _dustParticle.transform.localPosition;
        _agent.speed = _walkSpeed;
    }

    private void OnEnable()
    {
        _visibilityArea.SubscribeOnBarFilled(ShowAndDetect);
        _walkableArea.SubscribeOnEnter(OnPlayerEnterWalkableTrigger);
        _walkableArea.SubscribeOnExit(OnPlayerExitWalkableTrigger);

        if (_activityTime is not ActivityPhase.Always && _activityTime is not ActivityPhase.Never)
            DayCycle.GPhaseChanged += CheckActivity;
    }

    private void OnDisable()
    {
        _visibilityArea.UnsubscribeOnBarFilled(ShowAndDetect);
        _walkableArea.UnsubscribeOnEnter(OnPlayerEnterWalkableTrigger);
        _walkableArea.UnsubscribeOnExit(OnPlayerExitWalkableTrigger);

        if (_activityTime is not ActivityPhase.Always && _activityTime is not ActivityPhase.Never)
            DayCycle.GPhaseChanged -= CheckActivity;
    }

    protected override void Start()
    {
        base.Start();

        //if (_activityTime is not ActivityPhase.Never)
        _visibilityArea.SetLockBar(true);

        //if (_activityTime is not ActivityPhase.Always)
        CheckActivity(DayCycle.Instance.CurrentPhase);
    }

    protected override void FixedUpdate()
    {
        TryFollow();
        base.FixedUpdate();
    }

    public void Catch(MovementController player)
    {
        if (_isSleeping)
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
        _animatorController.WalkBoolean(false);
        _animatorController.RunBoolean(false);

        if (_isGoingSleep)
        {
            Hide();
            _isGoingSleep = false;
            SetSleepState(true);
        }
        base.Stop();
    }

    private void OnPlayerEnterWalkableTrigger(MovementController player)
    {
        _player = player;
        if (_isSleeping)
            return;

        _currentTween.Kill();
        _isGoingSleep = false;
        Stop();
        Detect();
    }

    private void OnPlayerExitWalkableTrigger(MovementController player)
    {
        _player.NotNotice();
        _player = null;
        if (_isSleeping && _lockedControls)
            return;

        Stop();
        _agent.speed = _walkSpeed;
        _currentTween.Kill();
        _currentTween = DOVirtual.DelayedCall(2.0f, () => CheckActivity(DayCycle.Instance.CurrentPhase));
    }

    private void ShowAndDetect()
    {
        Show();
        Detect();
    }

    private void Detect()
    {
        AudioManager.Instanse.Play(AudioType.DogBarking);
        GShowQuickMessage?.Invoke(new($"{Translation.GetAngryDogName()}!", 1.0f, true));
        _player.Notice();
        _rigidbody.isKinematic = false;
        _agent.speed = _runSpeed;
        if (_isSleeping)
            _currentTween = DOVirtual.DelayedCall(0.5f, () => _isSleeping = false);
    }

    private void Show()
    {
        _mesh.SetActive(true);
        PlayDustParticle();
        _ZZZParticle.SetActive(false);
        _lockedControls = false;
        _visibilityArea.SetActiveVisibilityBar(false);
    }

    private void Hide()
    {
        _isSleeping = true;
        _lockedControls = true;
        _rigidbody.isKinematic = true;
        _mesh.SetActive(false);
        _ZZZParticle.SetActive(_isSleeping);
        _visibilityArea.SetLockBar(false);
        _visibilityArea.DecreaseImmediately();
        PlayDustParticle();
    }

    private void GoSleep()
    {
        if (_lockedControls)
            return;

        _goNextPointAfterStopping = false;
        Stop();
        _isGoingSleep = true;
        GoTo(_visibilityArea.EntrancePoint.position);
    }

    private bool TryFollow()
    {
        if (_isSleeping || !Followed || _lockedControls)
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
            if (_isSleeping)
            {
                Show();
                SetSleepState(false);
            }
            if (!Followed)
            {
                _goNextPointAfterStopping = true;
                FollowTrajectory();
            }
        }
        else
        {
            if (!Followed)
                GoSleep();
        }    
    }

    private void SetSleepState(bool value)
    {
        _isSleeping = value;
        _ZZZParticle.SetActive(value);
        _visibilityArea.Refresh();
        _visibilityArea.SetLockBar(!value);
    }

    private void PlayDustParticle()
    {
        _dustParticle.transform.parent = transform;
        _dustParticle.transform.localPosition = _dustPosition;
        _dustParticle.transform.parent = transform.parent;
        _dustParticle.Play();
    }
}
