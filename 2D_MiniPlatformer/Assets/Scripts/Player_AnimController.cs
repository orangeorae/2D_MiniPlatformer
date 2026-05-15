using System.Security.Cryptography;
using UnityEngine;

public enum Player_AnimState
{
    None = 0,
    Idle = 1,
    Walk=2
}
public class Player_AnimController : MonoBehaviour
{

    [SerializeField] private Animator Player_Animator;

    private Player_AnimState currentState;

    public void SetPlayerAnimState(Player_AnimState newstate)
    {
        currentState = newstate;

        switch (currentState)
        {
            case Player_AnimState.Idle:
                ResetAllAnimParameters();
                break;
            case Player_AnimState.Walk:
                Player_Animator.SetBool("IsWalk", true);
                break;

            default:
                ResetAllAnimParameters();
                Debug.LogWarning("올바르지 않은 상태입니다.");
                break;
        }
    }

    private void ResetAllAnimParameters()
    {
        Player_Animator.SetBool("IsWalk", false);
    }
}
