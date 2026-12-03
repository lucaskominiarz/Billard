using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField]
    private Transform target;
    [SerializeField]
    private float rotationSpeed = 2f;
    [SerializeField]
    private float height = 2f;
    [SerializeField]
    private float distance = 5f;

    [SerializeField] private float minPos = -30f;
    [SerializeField] private float maxPos = 30f;

    private float _rotationX = 0f;
    private float _rotationY = 0f;
    
    void Update()
    {
        _rotationY += Input.GetAxis("Mouse X") * rotationSpeed;
        _rotationX -= Input.GetAxis("Mouse Y") * rotationSpeed;

        _rotationX = Mathf.Clamp(_rotationX, minPos, maxPos);

        Quaternion rotation = Quaternion.Euler(_rotationX, _rotationY, 0);
        transform.rotation = rotation;

        Vector3 position = target.position + rotation * new Vector3(0, 0.8f, -distance) + new Vector3(0, height, 0);
        transform.position = position;

    }
}