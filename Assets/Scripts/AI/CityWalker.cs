using UnityEngine;
using UnityEngine.AI;

public class CityWalker : PathTrajectory
{
    [SerializeField] private MovableAnimatorController _animatorController;

    public override void FollowTrajectory()
    {
        if (_animatorController != null)
            _animatorController.WalkBoolean(true);
        base.FollowTrajectory();
    }

    protected override void Stop()
    {
        if (_animatorController != null)
            _animatorController.WalkBoolean(false);
        base.Stop();
    }
}
