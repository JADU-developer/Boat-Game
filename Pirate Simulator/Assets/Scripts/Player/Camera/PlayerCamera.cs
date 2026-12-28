using UnityEngine;

public struct CameraInput
{
    public Vector2 lookInput;
}

public class PlayerCamera : MonoBehaviour
{
    [SerializeField, Range(0, 2)] private float sensitivity = 0.1f;
    [SerializeField] private float minPitch = -89f;
    [SerializeField] private float maxPitch = 89f;
    private Vector3 _eulerAngles;

    public void Initialize(Transform target)
    {
        transform.position = target.position;
        transform.rotation = target.rotation;
        transform.eulerAngles = _eulerAngles = target.eulerAngles;

        _eulerAngles = target.eulerAngles;
        if (_eulerAngles.x > 180f)
        {
            _eulerAngles.x -= 360f;
        }
        _eulerAngles.x = Mathf.Clamp(_eulerAngles.x, minPitch, maxPitch);

        transform.eulerAngles = _eulerAngles;
    }

    public void UpdatePosition(Transform target)
    {
        transform.position = target.position;
    }

    public void UpdateRotation(CameraInput input)
    {
        _eulerAngles += new Vector3(-input.lookInput.y, input.lookInput.x) * sensitivity;
        _eulerAngles.x = Mathf.Clamp(_eulerAngles.x, minPitch, maxPitch);
        transform.eulerAngles = _eulerAngles;
    }
}