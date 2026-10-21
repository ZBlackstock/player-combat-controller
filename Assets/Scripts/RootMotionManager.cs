using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RootMotionManager : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 totalMoved; // debug only

    Animator animator;
    Rigidbody rb;
    Vector3 pendingDelta;
    Quaternion pendingRot = Quaternion.identity;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (target == null) target = transform.parent;
        rb = target.GetComponent<Rigidbody>();
    }

    void OnAnimatorMove()
    {
        totalMoved += animator.deltaPosition;
        pendingDelta += animator.deltaPosition;
        pendingRot = animator.deltaRotation * pendingRot;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + pendingDelta);
        rb.MoveRotation(rb.rotation * pendingRot);
        pendingDelta = Vector3.zero;
        pendingRot = Quaternion.identity;
    }
}