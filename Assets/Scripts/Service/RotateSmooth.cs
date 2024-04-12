using UnityEngine;

public class RotateSmooth : MonoBehaviour
{
    [SerializeField] private Vector3 _angle;
    [SerializeField] private float _speed;

    private void Update()
    {
        transform.eulerAngles += _speed * Time.deltaTime * _angle;
    }
}
