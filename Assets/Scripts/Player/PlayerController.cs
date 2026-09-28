using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    private Rigidbody rb;
    [SerializeField] private float moveSpeed;
    private float minMoveSpeedCurrent;
    [SerializeField] private float minMoveSpeedDefault;
    [SerializeField] private float minMoveSpeedLowered; // game feel, lowers slightly once player is moving.
    private Camera mainCamera;
    [SerializeField] private Animator animator;
    [field: SerializeField] public CameraLockOn cameraLockOn { get; private set; }
    [field: SerializeField] public UI_LockOnVisual lockOnUI { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        rb = GetComponent<Rigidbody>();
        mainCamera = FindFirstObjectByType<Camera>();
    }

    private void Update()
    {
        SetAnimatorVariables();
    }

    private void FixedUpdate()
    {
        rb.angularVelocity = Vector3.zero;
        HandleMovement();
        HandleRotate();
    }

    private void HandleMovement()
    {
        if (PlayerInputController.Instance.moveInputVector.magnitude > minMoveSpeedCurrent)
        {
            float cameraHeading = mainCamera.transform.eulerAngles.y;
            Quaternion controlRotation = Quaternion.Euler(0, cameraHeading, 0);
            Vector3 leftStickInputRelative = controlRotation * PlayerInputController.Instance.moveInputVector;
            Vector3 targetVelocity = leftStickInputRelative * moveSpeed;
            targetVelocity.y = rb.linearVelocity.y;
            rb.linearVelocity = targetVelocity;
            minMoveSpeedCurrent = minMoveSpeedLowered;
            //  print("Rotation = " + leftStickInputRelative + ". Rotation raw = "+ controlRotation.eulerAngles);
        }
        else
        {
            Vector3 stoppedVelocity = Vector3.zero;
            stoppedVelocity.y = rb.linearVelocity.y;
            rb.linearVelocity = stoppedVelocity;
            minMoveSpeedCurrent = minMoveSpeedDefault;
        }

        MatchAnimationSpeedWithMoveSpeed();
    }

    private void HandleRotate()
    {
        if (cameraLockOn.isLockedOn)
        {
            Vector3 lookDir = cameraLockOn.lockOnTarget.position - transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir, Vector3.up);
                rb.MoveRotation(targetRot);
            }
            return;
        }

        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            Vector3 flatVel = rb.linearVelocity;
            flatVel.y = 0f;
            if (flatVel.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(flatVel, Vector3.up);
                rb.MoveRotation(targetRot);
            }
        }
    }

    private void SetAnimatorVariables()
    {
        animator.SetBool("isLockedOn", cameraLockOn.isLockedOn);

        if (PlayerInputController.Instance.moveInputVector.magnitude < minMoveSpeedCurrent)
        {
            animator.SetFloat("moveInputX", 0);
            animator.SetFloat("moveInputZ", 0);
            animator.SetFloat("leftStickAngle", 0);
            animator.SetFloat("moveInputMagnitude", 0);
            return;
        }
        animator.SetFloat("moveInputX", PlayerInputController.Instance.moveInputVector.x);
        animator.SetFloat("moveInputZ", PlayerInputController.Instance.moveInputVector.z);
        animator.SetFloat("leftStickAngle", PlayerInputController.Instance.leftStickAngle);
        animator.SetFloat("moveInputMagnitude", PlayerInputController.Instance.moveInputVector.magnitude);
    }

    private void MatchAnimationSpeedWithMoveSpeed()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName("Walk") || PlayerInputController.Instance.moveInputVector.magnitude < minMoveSpeedCurrent)
        {
            animator.speed = 1;
            return;
        }
        if (IsInCombat())
        {
            animator.speed = Mathf.Clamp(PlayerInputController.Instance.moveInputVector.magnitude /2, 0, 1);
        }
        else
        {
            animator.speed = PlayerInputController.Instance.moveInputVector.magnitude;
        }
    }

    private bool IsInCombat()
    {
        return cameraLockOn.isLockedOn;
    }
}
