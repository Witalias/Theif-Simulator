using UnityEngine;

public class AttachTo : MonoBehaviour
{
    [SerializeField] private Transform _object;

    private Vector3 _offset;

    private void Start()
    {
        transform.parent = null;
        _offset = transform.position - _object.position;
    }

    private void LateUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, _object.position + _offset, float.MaxValue);
    }
}
