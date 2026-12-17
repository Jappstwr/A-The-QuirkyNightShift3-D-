using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _walkSpeed = 15.0f;
    [SerializeField] private float _runSpeed = 25.0f;
    [SerializeField] private float _crouchSpeed = 8.0f;

    [SerializeField] private float _jumpForce = 8.0f;
    [SerializeField] private float _gravity = 20.0f;

    [Header("Script")]
    public bool canMove = true;
    public CameraController cameraScript; 


    [Header("Input system + Camera Settings")]
    private CharacterController _characterController;

    private InputAction _moveInput;

    [SerializeField] private float currentMoveSpeed;
    private Vector3 moveDirection = Vector3.zero;


    void Start()
    {
        _characterController = GetComponent<CharacterController>();

        _moveInput = InputSystem.actions.FindAction("Move");

        currentMoveSpeed = _walkSpeed;
    }

    void Update()
    {
        if (cameraScript.isCameraOpen)
        {
            return; 
        }

        Vector2 moveVector = _moveInput.ReadValue<Vector2>();

        //bool isMoving = moveVector.magnitude > 0.01f;
        //bool isRunning = _runInput.IsPressed();
        //bool isCrouching = _crouchInput.IsPressed();

        currentMoveSpeed = _walkSpeed;

        //_camAnim.SetBool("isWalk", isMoving && !isRunning && !isCrouching);

        //_camAnim.SetBool("isRun", isMoving && isRunning);

        //_camAnim.SetBool("isIdle", !isMoving && !isCrouching);

        //_camAnim.SetBool("isCrouch", !isMoving && isCrouching && !isRunning);

        //_camAnim.SetBool("isCrouchWalk", isMoving && isCrouching && !isRunning);

        HandleMovement(moveVector);
    }

    private void HandleMovement(Vector2 moveVector)
    {
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        float oldY = moveDirection.y;

        Vector2 newSpeed = new Vector2(moveVector.y * currentMoveSpeed, moveVector.x * currentMoveSpeed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);

        moveDirection.y = oldY;

        if (!_characterController.isGrounded)
        {
            moveDirection.y -= _gravity * Time.deltaTime;
        }
        _characterController.Move(moveDirection * Time.deltaTime);
    }
}
