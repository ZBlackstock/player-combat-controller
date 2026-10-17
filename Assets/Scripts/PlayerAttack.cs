using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private AnimatorStateInfo animatorStateInfo;
    private AnimatorClipInfo[] animatorClipInfo;
    private bool isAttacking;

    void Update()
    {
        if (PlayerInputController.Instance.attack && !isAttacking)
        {
            PlayerController.Instance.animator.SetTrigger("attack");
        }
        SetAnimatorVariables();
    }

    private void SetAnimatorVariables()
    {
        animatorClipInfo = PlayerController.Instance.animator.GetCurrentAnimatorClipInfo(0);
        animatorStateInfo = PlayerController.Instance.animator.GetCurrentAnimatorStateInfo(0);

        if (animatorClipInfo.Length == 0)
        {
            return;
        }

        isAttacking = animatorClipInfo[0].clip.name.Contains("Attack") && animatorStateInfo.normalizedTime < 0.95f;
        PlayerController.Instance.animator.SetBool("isAttacking", isAttacking);
    }
}
