using UnityEngine;

public class EnemyHealthToCamera : MonoBehaviour
{
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCamera == null) return;

        Vector3 camEuler = mainCamera.transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(camEuler.x,0f,0f);
        // transform.rotation = Quaternion.LookRotation(transform.position - mainCamera.transform.position);
    }
}
