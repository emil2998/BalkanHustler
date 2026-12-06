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
    private Vector3 lookDirection;


    private AudioSource ass;
    private CharacterController characterController;
    private PlayerAnimation animations;
    private Camera mainCamera;

    public event Action<bool> OnAimLimitReached;
    // true = limit reached, false = free to aim

    private void Awake()
    {
        animations = GetComponent<PlayerAnimation>();
        characterController = GetComponent<CharacterController>();
        mainCamera = Camera.main;
        ass = GetComponent<AudioSource>();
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
        //PlayerRotate();
        PlayerRotateByMovement();
        UpdateLook();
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
    private void PlayerRotateByMovement()
    {
        Vector3 targetDirection = Vector3.zero;

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            // Moving - rotate by movement direction
            targetDirection = moveDirection;
        }
        else if (lookDirection.sqrMagnitude > 0.01f)
        {
            // Idle - rotate by look direction
            targetDirection = lookDirection;
        }

        if (targetDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.deltaTime
            );
        }
        /*
        // Only rotate if the player is moving
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }*/
    }
    private float smoothedLookValue = 0f;
    [SerializeField] private float lookSmoothSpeed = 6f; // adjust to taste (lower = slower)

    private void UpdateLook()
    {
        if (lookInput.sqrMagnitude < 0.01f)
        {
            animations.UpdateLook(0f); // No input neutral
            return;
        }

        Vector3 forward = moveDirection.sqrMagnitude > 0.01f ? moveDirection : transform.forward;
        Vector3 toMouse;

        // Determine if using mouse or right stick
        bool isMouse = lookInput.magnitude > 2f; // Mouse input is usually in screen pixels (>1)

        if (isMouse)
        {
            
            // Reject invalid screen positions
            if (float.IsNaN(lookInput.x) || float.IsNaN(lookInput.y) ||
                float.IsInfinity(lookInput.x) || float.IsInfinity(lookInput.y))
            {
                return;
            }
            // Mouse: convert screen position to world
            Ray ray = mainCamera.ScreenPointToRay(lookInput);
            Plane groundPlane = new(Vector3.up, Vector3.zero);

            if (groundPlane.Raycast(ray, out float distance))
            {
                Vector3 mouseWorldPos = ray.GetPoint(distance);
                toMouse = mouseWorldPos - transform.position;
                toMouse.y = 0;
            }
            else
            {
                return; // Mouse raycast failed
            }
        }
        else
        {
            // Right stick: directly use vector
            toMouse = new Vector3(lookInput.x, 0, lookInput.y);
            if (toMouse.sqrMagnitude < 0.01f)
            {
                return; // Stick is neutral
            }
                
              
        }
        lookDirection = toMouse.normalized;

        // Angle between forward and target direction
        float angle = Vector3.SignedAngle(forward, toMouse, Vector3.up);

        // Normalize angle to -1…1
        float turnValue = Mathf.Clamp(angle / 90f, -1f, 1f);


        smoothedLookValue = Mathf.Lerp(smoothedLookValue, turnValue, lookSmoothSpeed * Time.deltaTime);
        animations.UpdateLook(smoothedLookValue);
        //animations.UpdateLook(turnValue);

        if(turnValue >=1f || turnValue <= -1f)
        {
            OnAimLimitReached?.Invoke(true);
        }
        else
        {
            OnAimLimitReached?.Invoke(false);
        }
    }



    /*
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
    }*/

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
            if (ass.isPlaying)
            {
                ass.Stop();
            }
            return;
        }
        if (IsRunning)
        {
            animations.UpdateWalking(false);
            animations.UpdateRunning(true);
            if (!ass.isPlaying) {
                ass.loop = true;
                ass.Play();
            }

            
        }
        else
        {
            animations.UpdateWalking(true);
            animations.UpdateRunning(false);
            if (!ass.isPlaying)
            {
                ass.loop = true;
                ass.Play();
            }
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
