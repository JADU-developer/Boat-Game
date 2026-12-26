using System;
using UnityEngine;

public class PlayerCameraLean : MonoBehaviour
{
    [SerializeField] private float attackDamping = 0.5f;
    [SerializeField] private float decayDamping = 0.3f;
    [SerializeField] private float normalStrength = 0.075f; 
    [SerializeField] private float slideStrength = 0.8f; 
    [SerializeField] private float strengthResponse = 5f;


    private Vector3 _dampedAcceleration;
    private Vector3 _dampedAccelerationVelocity;
    private float _smoothStrength;
    public void Initialize()
    {
        _smoothStrength = normalStrength;
    }

    public void UpdateLean(float deltaTime , bool isSliding , Vector3 acceleration , Vector3 up)
    {
        Vector3 plainerAcceleration = Vector3.ProjectOnPlane(acceleration , up);
        float damping = plainerAcceleration.magnitude >  _dampedAcceleration.magnitude ? attackDamping : decayDamping;

        _dampedAcceleration = Vector3.SmoothDamp(
            current: _dampedAcceleration,
            target: plainerAcceleration,
            currentVelocity: ref _dampedAccelerationVelocity,
            smoothTime: damping,
            maxSpeed : float.PositiveInfinity,
            deltaTime: deltaTime
        );

        Vector3 leanAxis = Vector3.Cross(_dampedAcceleration.normalized , up).normalized;

        transform.localRotation = Quaternion.identity;

        float targetStrength = isSliding ? slideStrength : normalStrength;
        _smoothStrength = Mathf.Lerp(_smoothStrength , targetStrength , 1f - MathF.Exp(-strengthResponse * deltaTime));

        transform.rotation = Quaternion.AngleAxis(-_dampedAcceleration.magnitude * _smoothStrength , leanAxis) * transform.rotation;
    }
}
