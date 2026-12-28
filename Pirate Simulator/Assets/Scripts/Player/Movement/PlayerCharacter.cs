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
    Slide,
}

public struct CharacterState
{
    public bool grounded;
    public Stance stance;
    public Vector3 velocity;
    public Vector3 acceleration;
}

public struct CharacterInput
{
    public Quaternion rotation;
    public Vector2 move;
    public bool jump;
    public bool jumpSustain;
    public bool sprint;
    public CrouchInput crouch;
}

public class PlayerCharacter : MonoBehaviour, ICharacterController
{

    [SerializeField, TextArea] private string tempDebugCharacterStance;
    [SerializeField, TextArea] private string tempDebugCharacterIsGrounded;
    [Space(10)]

    [SerializeField] private KinematicCharacterMotor motor;
    [SerializeField] private Transform root;
    [SerializeField] private Transform cameraTarget;
    [Space(5)]

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 15f;
    [SerializeField] private float sprintSpeed = 20f;
    [SerializeField] private float crouchSpeed = 5f;
    [SerializeField] private float walkResponse = 25f;
    [SerializeField] private float sprintResponse = 20f;
    [SerializeField] private float crouchResponse = 25f;
    [Space(5)]

    [Header("Slide")]
    [SerializeField] private bool canSlide = true;
    [SerializeField] private float slideStartSpeed = 25f;
    [SerializeField] private float slideEndSpeed = 15f;
    [SerializeField] private float slideFriction = 0.8f;
    [SerializeField] private float slideSteerAcceleration = 5f;
    [SerializeField] private float slideGravity = -90;
    [Space(5)]

    [Header("Jump")]
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private float coyoteTime = 0.25f;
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

    private CharacterState _state;
    private CharacterState _lastState;
    private CharacterState _tempState;

    private Collider[] _uncrouchOverlapColliderResult;

    private Quaternion _requestedRotation;
    private Vector3 _requestedMovement;
    private bool _requestedJump;
    private bool _requestedSustainedJump;
    private bool _requestedSprint;
    private bool _requestedCrouch;
    private bool _requestedCrouchInAir;


    private float _timeSinceUngrounded;
    private float _timeSinceJumpRequested;

    private bool _ungroundedDueToJump;

    public void Initialize()
    {
        _state.stance = Stance.Stand;
        _lastState = _state;
        _uncrouchOverlapColliderResult = new Collider[8];
        motor.CharacterController = this;

        motor.SetCapsuleDimensions(
                radius: motor.Capsule.radius,
                height: standHeight,
                yOffset: standHeight * 0.5f
            );
    }

    public void UpdateInput(CharacterInput input)
    {
        _requestedRotation = input.rotation;

        _requestedMovement = new Vector3(input.move.x, 0, input.move.y);
        _requestedMovement = Vector3.ClampMagnitude(_requestedMovement, 1f);

        _requestedMovement = input.rotation * _requestedMovement;

        bool wasJumpRequested = _requestedJump;
        _requestedJump = _requestedJump || input.jump;
        if (_requestedJump && !wasJumpRequested)
        {
            _timeSinceJumpRequested = 0f;
        }

        _requestedSustainedJump = input.jumpSustain;

        _requestedSprint = input.sprint;

        bool wasRequestingCrouch = _requestedCrouch;
        _requestedCrouch = input.crouch switch
        {
            CrouchInput.Toggle => !_requestedCrouch,
            CrouchInput.None => _requestedCrouch,
            _ => _requestedCrouch,
        };
        if (_requestedCrouch && !wasRequestingCrouch)
            _requestedCrouchInAir = !_state.grounded;
        else if (!_requestedCrouch && wasRequestingCrouch) _requestedCrouchInAir = false;
    }

    public void UpdateBody(float deltaTime)
    {
        float currentHeight = motor.Capsule.height;
        float normalizedHeight = currentHeight / standHeight;

        float cameraTargetHeight = currentHeight * (_state.stance is Stance.Stand ? StandCameraHeight : crouchCameraHeight);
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
        _state.acceleration = Vector3.zero;

        if (motor.GroundingStatus.IsStableOnGround) //? on ground
        {
            _timeSinceUngrounded = 0f;
            _ungroundedDueToJump = false;

            Vector3 groundedMovement = motor.GetDirectionTangentToSurface
            (
                direction: _requestedMovement,
                surfaceNormal: motor.GroundingStatus.GroundNormal
            ) * _requestedMovement.magnitude;

            //* Start Slide
            if (canSlide)
            {
                bool moving = groundedMovement.sqrMagnitude > 0f;
                bool crouching = _state.stance is Stance.Crouch;
                bool wasStanding = _lastState.stance is Stance.Stand;
                bool wasInAir = !_lastState.grounded;

                if (moving && crouching && (wasStanding || wasInAir))
                {

                    _state.stance = Stance.Slide;

                    if (wasInAir)
                    {
                        currentVelocity = Vector3.ProjectOnPlane
                        (
                            vector: _lastState.velocity,
                            planeNormal: motor.GroundingStatus.GroundNormal
                        );
                    }

                    float effectiveSlideStartSpeed = slideStartSpeed;
                    if (!_lastState.grounded && !_requestedCrouchInAir)
                    {
                        effectiveSlideStartSpeed = 0f;
                        _requestedCrouchInAir = false;
                    }

                    float slideSpeed = MathF.Max(effectiveSlideStartSpeed, currentVelocity.magnitude);

                    currentVelocity = motor.GetDirectionTangentToSurface
                    (
                        direction: currentVelocity,
                        surfaceNormal: motor.GroundingStatus.GroundNormal
                    ) * slideSpeed;
                }
            }

            //* Move
            if (_state.stance is Stance.Stand or Stance.Crouch)
            {
                {
                    bool isStanding = _state.stance is Stance.Stand;
                    // float speed = _state.stance is Stance.Stand ? walkSpeed : crouchSpeed;
                    float speed = walkSpeed;
                    if (isStanding && _requestedSprint)
                    {
                        speed = sprintSpeed;
                    }
                    else
                    {
                        speed = crouchSpeed;
                    }

                    // float response = _state.stance is Stance.Stand ? walkResponse : crouchResponse;
                    float response = walkResponse;
                    if (isStanding && _requestedSprint)
                    {
                        response = sprintResponse;
                    }
                    else
                    {
                        response = crouchResponse;
                    }

                    Vector3 targetVelocity = groundedMovement * speed;
                    Vector3 moveVelocity = Vector3.Lerp
                    (
                        a: currentVelocity,
                        b: targetVelocity,
                        t: 1f - MathF.Exp(-response * deltaTime)
                    );

                    _state.acceleration = (moveVelocity - currentVelocity) / deltaTime;
                    currentVelocity = moveVelocity;
                }
            }
            else if (canSlide) //* continue sliding
            {
                currentVelocity -= currentVelocity * (slideFriction * deltaTime); //? sliding friction

                //? Slope Slide
                {
                    Vector3 force = Vector3.ProjectOnPlane(
                        vector: -motor.CharacterUp,
                        planeNormal: motor.GroundingStatus.GroundNormal
                    ) * slideGravity;

                    currentVelocity -= force * deltaTime;
                }

                //? steer when sliding
                {
                    float currentSpeed = currentVelocity.magnitude;
                    Vector3 targetVelocity = groundedMovement * currentSpeed;
                    Vector3 steerVelocity = currentVelocity;
                    Vector3 steerForce = (targetVelocity - steerVelocity) * slideSteerAcceleration * deltaTime;
                    steerVelocity += steerForce;
                    steerVelocity = Vector3.ClampMagnitude(steerVelocity, currentSpeed);

                    _state.acceleration = (steerVelocity - currentVelocity) / deltaTime;
                    currentVelocity = steerVelocity;
                }

                //? end sidle
                if (currentVelocity.magnitude < slideEndSpeed)
                {
                    _state.stance = Stance.Crouch;
                }

            }

        }
        else  //? in air.
        {
            _timeSinceUngrounded += deltaTime;

            //? air movement
            if (_requestedMovement.sqrMagnitude > 0f)
            {
                Vector3 plainerMovement = Vector3.ProjectOnPlane
                (
                    vector: _requestedMovement,
                    planeNormal: motor.CharacterUp
                ) * _requestedMovement.magnitude;

                Vector3 currentPlainerVelocity = Vector3.ProjectOnPlane
                (
                    vector: currentVelocity,
                    planeNormal: motor.CharacterUp
                );

                Vector3 movementForce = plainerMovement * airAcceleration * deltaTime;

                if (currentVelocity.magnitude < airSpeed)
                {
                    Vector3 targetPlainerVelocity = currentPlainerVelocity + movementForce;
                    targetPlainerVelocity = Vector3.ClampMagnitude(targetPlainerVelocity, airSpeed);

                    movementForce = targetPlainerVelocity - currentPlainerVelocity;
                }
                else if (Vector3.Dot(currentPlainerVelocity, movementForce) > 0)
                {
                    Vector3 constrainedMovementForce = Vector3.ProjectOnPlane
                    (
                        vector: movementForce,
                        planeNormal: currentPlainerVelocity.normalized
                    );

                    movementForce = constrainedMovementForce;
                }

                if (motor.GroundingStatus.FoundAnyGround)
                {
                    if (Vector3.Dot(movementForce, currentVelocity + movementForce) > 0)
                    {
                        Vector3 obstructionNormal = Vector3.Cross
                        (
                            lhs: motor.CharacterUp,
                            rhs: Vector3.Cross
                            (
                                motor.CharacterUp,
                                motor.GroundingStatus.GroundNormal
                            )
                        ).normalized;

                        movementForce = Vector3.ProjectOnPlane(movementForce, obstructionNormal);
                    }
                }

                currentVelocity += movementForce;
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

        //? JUMP
        if (_requestedJump)
        {
            bool grounded = motor.GroundingStatus.IsStableOnGround;
            bool canCoyoteJump = _timeSinceUngrounded < coyoteTime && !_ungroundedDueToJump;


            if (grounded || canCoyoteJump)
            {
                _requestedJump = false;
                _requestedCrouch = false;
                _requestedCrouchInAir = false;

                motor.ForceUnground(0f);
                _ungroundedDueToJump = true;

                float currentVerticalSpeed = Vector3.Dot(currentVelocity, motor.CharacterUp);
                float targetVerticalSpeed = Mathf.Max(currentVerticalSpeed, jumpForce);

                currentVelocity += motor.CharacterUp * (targetVerticalSpeed - currentVerticalSpeed);
            }
            else
            {
                _timeSinceJumpRequested += deltaTime;
                bool canJumpLater = _timeSinceJumpRequested < coyoteTime;

                _requestedJump = canJumpLater;
            }
        }
    }

    public void BeforeCharacterUpdate(float deltaTime)
    {
        _tempState = _state;
        //? crouch
        if (_requestedCrouch && _state.stance is Stance.Stand)
        {
            _state.stance = Stance.Crouch;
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
        if (!_requestedCrouch && _state.stance is not Stance.Stand)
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
                _state.stance = Stance.Stand;
            }
        }

        _state.grounded = motor.GroundingStatus.IsStableOnGround;
        _state.velocity = motor.Velocity;

        _lastState = _tempState;


        tempDebugCharacterIsGrounded = _state.grounded.ToString();
        tempDebugCharacterStance = _state.stance.ToString();
    }


    public void PostGroundingUpdate(float deltaTime)
    {
        if (!motor.GroundingStatus.IsStableOnGround && _state.stance is Stance.Slide && canSlide)
        {
            _state.stance = Stance.Crouch;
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

    public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
    {

    }

    public Transform GetCameraTarget() => cameraTarget;
    public CharacterState GetState() => _state;
    public CharacterState GetLastState() => _lastState;

    public void SetPosition(Vector3 pos, bool killVelocity)
    {
        motor.SetPosition(pos);
        if (killVelocity)
        {
            motor.BaseVelocity = Vector3.zero;
        }
    }
}