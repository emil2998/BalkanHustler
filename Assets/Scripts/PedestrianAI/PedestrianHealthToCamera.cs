using UnityEngine;

public class EnemyHealthToCamera : MonoBehaviour
{
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;  // Cache main camera reference
    }

    private void LateUpdate()
    {
        if (mainCamera == null) return;

        // Make the canvas face the camera directly
        transform.rotation = Quaternion.LookRotation(transform.position - mainCamera.transform.position);
    }
}
