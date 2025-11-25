using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animatorPlayer;
    public void AnimationsUpdate(Vector2 input)
    {
        animatorPlayer.SetFloat("Horizontal", input.x, 0.1f, Time.deltaTime);
        animatorPlayer.SetFloat("Vertical", input.y, 0.1f, Time.deltaTime);
    }

    public void UpdateWalking(bool isWalking)
    {
        animatorPlayer.SetBool("IsWalking", isWalking);
    }

}
