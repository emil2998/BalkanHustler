using UnityEngine;

public class TestSHooting : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private bool canShoot;
    private void Awake()
    {
        canShoot = false;
        playerMovement = GetComponent<PlayerMovement>();
        
    }

    private void OnEnable()
    {
        playerMovement.OnAimLimitReached += HandleAimLimit;
    }

    private void Update()
    {
        Debug.Log(canShoot);
    }

    private void HandleAimLimit(bool limitReached)
    {
        canShoot = !limitReached; // Disable shooting when limit reached
    }

}
