using UnityEngine;

[RequireComponent(typeof(TriggerZone))]
public class DeleteArrowWhenEnter : MonoBehaviour
{
    private TriggerZone _triggerZone;

    private void Awake()
    {
        _triggerZone = GetComponent<TriggerZone>();
    }

    private void OnEnable()
    {
        _triggerZone.SubscribeOnEnter(Delete);
    }

    private void OnDisable()
    {
        _triggerZone.UnsubscribeOnEnter(Delete);
    }

    public void Delete(MovementController _)
    {
        Collider[] colliders = new Collider[1];
        Physics.OverlapSphereNonAlloc(transform.position, 1.0f, colliders, LayerMask.GetMask("Tutorial"));
        foreach (var collider in colliders)
        {
            if (collider != null)
                Destroy(collider.gameObject);
        }
        Destroy(this);
    }
}
