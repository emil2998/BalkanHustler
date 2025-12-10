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

}
