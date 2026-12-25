using UnityEngine;

public class Player : MonoBehaviour
{

    [SerializeField] private PlayerCharacter playerCharacter;
    [SerializeField] private PlayerCamera playerCamera;
    [SerializeField] private PlayerCameraSpring playerCameraSpring;

    private PlayerInputActions _inputActions;

    private void Awake()
    {
        _inputActions = new();
        _inputActions.Enable();

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDestroy()
    {
        _inputActions.Disable();
    }

    private void Start()
    {
        playerCharacter.Initialize();
        playerCamera.Initialize(playerCharacter.GetCameraTarget());
        playerCameraSpring.Initialize();
    }


    private void Update()
    {
        CameraInput cameraInput = new CameraInput
        {
            lookInput = _inputActions.Player.Look.ReadValue<Vector2>(),
        };

        playerCamera.UpdateRotation(cameraInput);

        CharacterInput characterInput = new CharacterInput
        {
            rotation = playerCamera.transform.rotation,
            move = _inputActions.Player.Move.ReadValue<Vector2>(),
            jump = _inputActions.Player.Jump.WasPressedThisFrame(),
            jumpSustain = _inputActions.Player.Jump.IsPressed(),
            sprint = _inputActions.Player.Sprint.IsPressed(),
            crouch = _inputActions.Player.Crouch.WasPressedThisFrame() ? CrouchInput.Toggle : CrouchInput.None,
        };

        playerCharacter.UpdateInput(characterInput);
        playerCharacter.UpdateBody(Time.deltaTime);
    }

    private void LateUpdate()
    {
        float deltaTime = Time.deltaTime;
        Transform cameraTarget = playerCharacter.GetCameraTarget();

        playerCamera.UpdatePosition(cameraTarget);
        playerCameraSpring.UpdateSpring(deltaTime , cameraTarget.up);
    }
}
