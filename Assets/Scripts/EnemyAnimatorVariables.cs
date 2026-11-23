using UnityEngine;

public class EnemyAnimatorVariables : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Animator animator;


    void LateUpdate()
    {
        animator.SetFloat("relativeVelocityAngle", Vector3.SignedAngle(transform.forward, PlayerController.Instance.transform.position - transform.position, Vector3.up));
        animator.SetFloat("velocityMagnitude", rb.linearVelocity.magnitude);
    }
}
