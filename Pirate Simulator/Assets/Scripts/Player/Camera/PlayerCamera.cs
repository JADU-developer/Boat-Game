using Unity.Mathematics;
using UnityEngine;

public struct CameraInput
{
    public Vector2 lookInput;
}

public class PlayerCamera : MonoBehaviour
{
    [SerializeField , Range(0 , 2)] private float sensitivity = 0.1f;
    private Vector3 _eulerAngles;
    
    public void Initialize(Transform target)
    {
        transform.position = target.position;
        transform.rotation = target.rotation;
        transform.eulerAngles = _eulerAngles = target.eulerAngles;
    }

    public void UpdatePosition(Transform target)
    {
        transform.position = target.position;
    }

    public void UpdateRotation(CameraInput input)
    {
        _eulerAngles += new Vector3(-input.lookInput.y , input.lookInput.x) * sensitivity;
        transform.eulerAngles = _eulerAngles;

    }
}