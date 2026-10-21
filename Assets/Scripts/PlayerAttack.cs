using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private AnimatorStateInfo animatorStateInfo;
    private AnimatorClipInfo[] animatorClipInfo;
    public bool isAttacking { get; private set; }

    void Update()
    {
        if (!isAttacking)
        {
            PlayerController.Instance.animator.SetBool("attackRight", PlayerInputController.Instance.attackRight);
            PlayerController.Instance.animator.SetBool("attackLeft", PlayerInputController.Instance.attackLeft);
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

        isAttacking = animatorClipInfo[0].clip.name.Contains("ttack") && animatorStateInfo.normalizedTime < 0.95f;
        PlayerController.Instance.animator.SetBool("isAttacking", isAttacking);
    }
}
