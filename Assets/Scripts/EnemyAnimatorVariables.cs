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
}
