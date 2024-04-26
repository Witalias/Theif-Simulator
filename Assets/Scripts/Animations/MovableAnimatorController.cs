using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class MovableAnimatorController : MonoBehaviour
{
    private int WALK_BOOLEAN = Animator.StringToHash("Walk");
    private int RUN_BOOLEAN = Animator.StringToHash("Run");
    private int IDLE_STATE_BOOLEAN = Animator.StringToHash("Idle State");

    [SerializeField] protected Animator _animator;
    [SerializeField] private bool _hasAlternativeIdleStates = true;

    public void WalkBoolean(bool value)
    {
        _animator.SetBool(WALK_BOOLEAN, value);
        CheckIdle();
    }

    public void RunBoolean(bool value)
    {
        _animator.SetBool(RUN_BOOLEAN, value);
        CheckIdle();
    }

    private void CheckIdle()
    {
        if (_hasAlternativeIdleStates && !_animator.GetBool(WALK_BOOLEAN) && !_animator.GetBool(RUN_BOOLEAN))
            _animator.SetInteger(IDLE_STATE_BOOLEAN, Random.Range(0, 5));
    }
}
