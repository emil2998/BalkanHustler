using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    private Vector2 moveInput;
    private Vector3 moveDirection;
    private Vector3 velocity;
    private Vector3 forward;
    private Vector3 right;
    private CharacterController characterController;
    [SerializeField] private float currentMovementSpeed = 5;
    [SerializeField] private float gravity = -9.81f;
    private PlayerAnimation animations;

    private void Awake()
    {
        animations = GetComponent<PlayerAnimation>();
        characterController = GetComponent<CharacterController>();
    }

    private void PlayerMove()
    {
        forward = Vector3.forward;
        right = Vector3.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;

        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }

        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
        }
        velocity.y += gravity * Time.deltaTime;
        Vector3 finalmove = currentMovementSpeed * moveDirection + velocity;
        characterController.Move(finalmove * Time.deltaTime);
    }

    private void Update()
    {
        PlayerMove();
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
}
