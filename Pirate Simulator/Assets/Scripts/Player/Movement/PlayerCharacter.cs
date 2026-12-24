using System;
using KinematicCharacterController;
using UnityEngine;

public enum CrouchInput
{
    None,
    Toggle,
}

public enum Stance
{
    Stand,
    Crouch,
}

public struct CharacterInput
{
    public Quaternion rotation;
    public Vector2 move;
    public bool jump;
    public bool jumpSustain;
    public CrouchInput crouch;
}

public class PlayerCharacter : MonoBehaviour, ICharacterController
{

    [SerializeField] private KinematicCharacterMotor motor;
    [SerializeField] private Transform root;
    [SerializeField] private Transform cameraTarget;
    [Space(5)]

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 15f;
    [SerializeField] private float crouchSpeed = 5f;
    [SerializeField] private float walkResponse = 25f;
    [SerializeField] private float crouchResponse = 25f;
    [Space(5)]

    [Header("Jump")]
    [SerializeField] private float jumpForce = 20f;
    [Space(5)]

    [Header("Air Time")]
    [SerializeField] private float airSpeed = 15f;
    [SerializeField] private float airAcceleration = 70f;
    [Space(5)]

    [Header("Gravity")]
    [SerializeField, Range(0, 1)] private float jumpSustainGravityMultiplayer = 0.4f;
    [SerializeField, Range(0, -50f)] private float gravity = -20f;
    [Space(5)]

    [Header("Height")]
    [SerializeField] private float standHeight = 2f;
    [SerializeField] private float crouchHeight = 1f;
    [SerializeField] private float crouchHeightResponse = 15f;
    [SerializeField, Range(0, 1)] private float StandCameraHeight = 0.9f;
    [SerializeField, Range(0, 1)] private float crouchCameraHeight = 0.7f;

    private Stance _stance;

    private Collider[] _uncrouchOverlapColliderResult;

    private Quaternion _requestedRotation;
    private Vector3 _requestedMovement;
    private bool _requestedJump;
    private bool _requestedSustainedJump;
    private bool _requestedCrouch;

    public void Initialize()
    {
        _stance = Stance.Stand;
        _uncrouchOverlapColliderResult = new Collider[8];
        motor.CharacterController = this;
    }

    public void UpdateInput(CharacterInput input)
    {
        _requestedRotation = input.rotation;

        _requestedMovement = new Vector3(input.move.x, 0, input.move.y);
        _requestedMovement = Vector3.ClampMagnitude(_requestedMovement, 1f);

        _requestedMovement = input.rotation * _requestedMovement;

        _requestedJump = _requestedJump || input.jump;
        _requestedSustainedJump = input.jumpSustain;

        _requestedCrouch = input.crouch switch
        {
            CrouchInput.Toggle => !_requestedCrouch,
            CrouchInput.None => _requestedCrouch,
            _ => _requestedCrouch,
        };
    }

    public void UpdateBody(float deltaTime)
    {
        float currentHeight = motor.Capsule.height;
        float normalizedHeight = currentHeight / standHeight;

        float cameraTargetHeight = currentHeight * (_stance is Stance.Stand ? StandCameraHeight : crouchCameraHeight);
        Vector3 rootTargetScale = new Vector3(1f, normalizedHeight, 1f);

        cameraTarget.localPosition = Vector3.Lerp
        (
            a: cameraTarget.localPosition,
            b: new Vector3(0f, cameraTargetHeight, 0f),
            t: 1f - Mathf.Exp(-crouchHeightResponse * deltaTime)
        );

        root.localScale = Vector3.Lerp
        (
            a: root.localScale,
            b: rootTargetScale,
            t: 1f - Mathf.Exp(-crouchHeightResponse * deltaTime)
        );

    }

    public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
    {
        Vector3 forward = Vector3.ProjectOnPlane(_requestedRotation * Vector3.forward, motor.CharacterUp);

        if (forward != Vector3.zero) currentRotation = Quaternion.LookRotation(forward, motor.CharacterUp);
    }

    public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
    {
        if (motor.GroundingStatus.IsStableOnGround)
        {
            //? on ground
            Vector3 groundedMovement = motor.GetDirectionTangentToSurface(_requestedMovement, motor.GroundingStatus.GroundNormal) * _requestedMovement.magnitude;

            float speed = _stance is Stance.Stand ? walkSpeed : crouchSpeed;
            float response = _stance is Stance.Stand ? walkResponse : crouchResponse;

            Vector3 targetVelocity = groundedMovement * speed;
            currentVelocity = Vector3.Lerp
            (
                a: currentVelocity,
                b: targetVelocity,
                t: 1f - MathF.Exp(-response * deltaTime)
            );
        }
        else
        {
            //? in air.

            //? air movement
            if (_requestedMovement.sqrMagnitude > 0f)
            {
                Vector3 plainerMovement = Vector3.ProjectOnPlane
                (
                    vector: _requestedMovement,
                    planeNormal : motor.CharacterUp
                ) * _requestedMovement.magnitude;

                Vector3 currentPlainerVelocity = Vector3.ProjectOnPlane
                (
                    vector: currentVelocity,
                    planeNormal : motor.CharacterUp
                );

                Vector3 movementForce  = plainerMovement * airAcceleration * deltaTime;
                Vector3 targetPlainerVelocity = currentPlainerVelocity + movementForce; 

                targetPlainerVelocity = Vector3.ClampMagnitude(targetPlainerVelocity , airSpeed);

                currentVelocity += targetPlainerVelocity - currentPlainerVelocity;
            }


            //? gravity
            float effectiveGravity = gravity;
            float verticalVelocity = Vector3.Dot(currentVelocity, motor.CharacterUp);
            if (_requestedSustainedJump && verticalVelocity > 0f) //? if still going up
            {
                effectiveGravity = effectiveGravity * jumpSustainGravityMultiplayer;
            }

            currentVelocity += motor.CharacterUp * effectiveGravity * deltaTime;
        }

        if (_requestedJump)
        {
            _requestedJump = false;
            motor.ForceUnground(0f);

            float currentVerticalSpeed = Vector3.Dot(currentVelocity, motor.CharacterUp);
            float targetVerticalSpeed = Mathf.Max(currentVerticalSpeed, jumpForce);

            currentVelocity += motor.CharacterUp * (targetVerticalSpeed - currentVerticalSpeed);
        }
    }

    public void BeforeCharacterUpdate(float deltaTime)
    {
        //? crouch
        if (_requestedCrouch && _stance is Stance.Stand)
        {
            _stance = Stance.Crouch;
            motor.SetCapsuleDimensions(
                radius: motor.Capsule.radius,
                height: crouchHeight,
                yOffset: crouchHeight * 0.5f
            );
        }

    }


    public void AfterCharacterUpdate(float deltaTime)
    {
        //? uncrouch
        if (!_requestedCrouch && _stance is not Stance.Stand)
        {
            motor.SetCapsuleDimensions(
                radius: motor.Capsule.radius,
                height: standHeight,
                yOffset: standHeight * 0.5f
            );

            var pos = motor.TransientPosition;
            var rot = motor.TransientRotation;
            var mask = motor.CollidableLayers;

            if (motor.CharacterOverlap(pos, rot, _uncrouchOverlapColliderResult, mask, QueryTriggerInteraction.Ignore) > 0)
            {
                _requestedCrouch = true;
                motor.SetCapsuleDimensions(
                radius: motor.Capsule.radius,
                height: crouchHeight,
                yOffset: crouchHeight * 0.5f);
            }
            else
            {
                _stance = Stance.Stand;
            }
        }


    }



    public bool IsColliderValidForCollisions(Collider coll)
    {
        return true;
    }

    public void OnDiscreteCollisionDetected(Collider hitCollider)
    {

    }

    public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
    {

    }

    public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
    {

    }

    public void PostGroundingUpdate(float deltaTime)
    {

    }

    public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
    {

    }

    public Transform GetCameraTarget() => cameraTarget;

    public void SetPosition(Vector3 pos , bool killVelocity)
    {
        motor.SetPosition(pos);
        if (killVelocity)
        {
            motor.BaseVelocity = Vector3.zero;
        }
    }


}