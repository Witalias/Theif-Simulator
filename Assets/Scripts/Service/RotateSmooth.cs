using UnityEngine;

public class RotateSmooth : MonoBehaviour
{
    [SerializeField] private Vector3 _angle;

    private void Update()
    {
        transform.eulerAngles += Time.deltaTime * _angle;
    }
}
