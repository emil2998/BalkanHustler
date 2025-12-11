using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animatorPlayer;

    public void UpdateWalking(bool isWalking)
    {
        animatorPlayer.SetBool("IsWalking", isWalking);
    }

    public void UpdateRunning(bool isRunning)
    {
        animatorPlayer.SetBool("IsRunning", isRunning);
    }

    public void UpdateLook(float lookAround)
    {
        animatorPlayer.SetFloat("Body_Horizontal_f", lookAround);
    }

    public void UpdateShooting(bool isShooting)
    {
        animatorPlayer.SetBool("Shoot_b", isShooting);     
    }

    public void UpdateAutomaticFire(bool isAutomatic)
    {
        animatorPlayer.SetBool("FullAuto_b", isAutomatic);
    }

}
