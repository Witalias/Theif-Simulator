using System;
using UnityEngine;
using UnityEngine.Events;

public class TriggerZone : MonoBehaviour
{
    [SerializeField] private UnityEvent OnPlayerEnter;
    [SerializeField] private UnityEvent OnPlayerExit;
    [SerializeField] private UnityEvent OnPlayerStay;

    private event Action<MovementController> OnEnter;
    private event Action<MovementController> OnExit;
    private event Action<MovementController> OnStay;

    private int _intersectionCount;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<MovementController>(out var player))
        {
            if (_intersectionCount++ == 0)
            {
                OnEnter?.Invoke(player);
                OnPlayerEnter?.Invoke();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<MovementController>(out var player))
        {
            if (--_intersectionCount == 0)
            {
                OnExit?.Invoke(player);
                OnPlayerExit?.Invoke();
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent<MovementController>(out var player))
        {
            OnStay?.Invoke(player);
            OnPlayerStay?.Invoke();
        }
    }

    public void SubscribeOnEnter(Action<MovementController> action) => OnEnter += action;

    public void UnsubscribeOnEnter(Action<MovementController> action) => OnEnter -= action;

    public void SubscribeOnExit(Action<MovementController> action) => OnExit += action;

    public void UnsubscribeOnExit(Action<MovementController> action) => OnExit -= action;

    public void SubscribeOnStay(Action<MovementController> action) => OnStay += action;

    public void UnsubscribeOnStay(Action<MovementController> action) => OnStay -= action;
}
