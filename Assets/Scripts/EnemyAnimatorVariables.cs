using UnityEngine;

public class EnemyAnimatorVariables : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Animator animator;


    void Update()
    {
        //animator.SetFloat("relativeAngle", Vector3.SignedAngle(transform.forward, PlayerController.Instance.transform.position - transform.position, Vector3.up));
        animator.SetFloat("relativeVelocityAngle", Vector3.SignedAngle(transform.forward, rb.linearVelocity, Vector3.up));
        animator.SetFloat("velocityMagnitude", rb.linearVelocity.sqrMagnitude > 0.001 ? rb.linearVelocity.sqrMagnitude : 0);
    }

    private void MatchAnimationSpeedWithMoveSpeed()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName("Walk") && !stateInfo.IsName("Jog") && !stateInfo.IsName("walk") && !stateInfo.IsName("jog"))
        {
            animator.speed = 1;
            return;
        }

        //IF ATTACKING OR OTHERWISE IN MOVE: RETURN!

        animator.speed = rb.linearVelocity.sqrMagnitude > 0.001 ? rb.linearVelocity.sqrMagnitude : 0;
    }
}
