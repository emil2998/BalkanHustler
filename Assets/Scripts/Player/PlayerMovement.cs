using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    private Vector2 moveInput;
    private Vector2 lookInput;

    private Vector3 moveDirection;
    private Vector3 velocity;

    private CharacterController characterController;
    [SerializeField] private float currentMovementSpeed = 5;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float rotationSpeed = 2f;

    private PlayerAnimation animations;
    private Camera mainCamera;

    private void Awake()
    {
        animations = GetComponent<PlayerAnimation>();
        characterController = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    private void PlayerMove()
    {
        moveDirection = new Vector3(moveInput.x, 0, moveInput.y).normalized;

        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
        }
        velocity.y += gravity * Time.deltaTime;
        Vector3 finalmove = currentMovementSpeed * moveDirection + velocity;
        characterController.Move(finalmove * Time.deltaTime);
    }

    private void PlayerRotate()
    {
        // --- Mouse rotation (if lookInput is large, assume mouse position) ---
        if (lookInput.magnitude > 2f) // mouse screen coordinates are large
        {
            Ray ray = mainCamera.ScreenPointToRay(lookInput);
            Plane ground = new Plane(Vector3.up, Vector3.zero);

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
            Vector3 lookDir = new Vector3(lookInput.x, 0, lookInput.y);
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    private void Update()
    {
        PlayerMove();
        PlayerRotate();
    }

    public void MovePlayerInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (moveInput != Vector2.zero)
        {
            animations.UpdateWalking(true);
        }
        else
        {
            animations.UpdateWalking(false);
        }
    }

    public void LookPlayerInput(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();     
    }
}
