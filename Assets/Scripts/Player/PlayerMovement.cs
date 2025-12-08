using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement settings")]
    [SerializeField] private float walkSpeed = 2.5f;
    [SerializeField] private float runSpeed = 5;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float rotationSpeed = 2f;


    private float currentMovementSpeed;
    public bool IsRunning { get; private set; }

    public Action OnRunningToogled;
    private bool isMoving;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector3 moveDirection;
    private Vector3 velocity;


    private CharacterController characterController;
    private PlayerAnimation animations;
    private Camera mainCamera;

    private void Awake()
    {
        animations = GetComponent<PlayerAnimation>();
        characterController = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    private void Start()
    {
        currentMovementSpeed = walkSpeed;
        IsRunning = false;
        OnRunningToogled?.Invoke();
    }
    private void Update()
    {
        PlayerMove();
        PlayerRotate();
    }

    private void PlayerMove()
    {
        moveDirection = new Vector3(moveInput.x, 0, moveInput.y).normalized;

        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
        }
        velocity.y += gravity * Time.deltaTime;
        Vector3 finalmove = (currentMovementSpeed * moveDirection) + velocity;
        characterController.Move(finalmove * Time.deltaTime);
    }

    private void PlayerRotate()
    {
        if (lookInput.magnitude > 2f)
        {
            Ray ray = mainCamera.ScreenPointToRay(lookInput);
            Plane ground = new(Vector3.up, Vector3.zero);

            if (ground.Raycast(ray, out float distance))
            {
                Vector3 worldPos = ray.GetPoint(distance);
                Vector3 dir = worldPos - transform.position;
                dir.y = 0;

                if (dir.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(dir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
                    return;
                }
            }
        }

        if (lookInput.sqrMagnitude > 0.01f)
        {
            Vector3 lookDir = new(lookInput.x, 0, lookInput.y);
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    public void RunPlayerInput(InputAction.CallbackContext context)
    {
        if (context.performed && isMoving)
        {
            IsRunning = !IsRunning;
            OnRunningToogled?.Invoke();
            if (IsRunning)
            {
                currentMovementSpeed = runSpeed;
            }
            else
            {
                currentMovementSpeed = walkSpeed;
            }
            UpdateMoveAnimation();
        }
    }
    public void OnRunButtonPushed()
    {

        IsRunning = !IsRunning;
        OnRunningToogled?.Invoke();
        if (IsRunning)
            {
                currentMovementSpeed = runSpeed;
            }
            else
            {
                currentMovementSpeed = walkSpeed;
            }
            UpdateMoveAnimation();
        
    }

    private void UpdateMoveAnimation()
    {
        if(!isMoving)
        {
            animations.UpdateWalking(false);
            animations.UpdateRunning(false);
            return;
        }
        if (IsRunning)
        {
            animations.UpdateWalking(false);
            animations.UpdateRunning(true);
        }
        else
        {
            animations.UpdateWalking(true);
            animations.UpdateRunning(false);
        }
     
    }


    public void MovePlayerInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (moveInput == Vector2.zero)
        {
            isMoving = false;
            IsRunning = false;
            OnRunningToogled?.Invoke();
            currentMovementSpeed = walkSpeed;
        }
        else 
        {
            isMoving = true;
        }
        UpdateMoveAnimation();
    }

    public void LookPlayerInput(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
}
