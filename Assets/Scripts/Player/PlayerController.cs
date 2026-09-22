using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    private Rigidbody rb;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float minMoveSpeed;
    private Camera mainCamera;
    [SerializeField] private Animator animator;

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
        HandleMovement();
        HandleRotate();
        SetAnimatorVariables();
    }

    private void HandleMovement()
    {
        if (PlayerInputController.Instance.moveInputVector.magnitude > minMoveSpeed)
        {
            float cameraHeading = mainCamera.transform.eulerAngles.y;
            Quaternion controlRotation = Quaternion.Euler(0, cameraHeading, 0);
            Vector3 RotatedMoveInputs = controlRotation * PlayerInputController.Instance.moveInputVector;
            Vector3 motion = RotatedMoveInputs * moveSpeed * Time.deltaTime;
            rb.linearVelocity += motion;
        }

        MatchAnimationSpeedWithMoveSpeed();
    }

    private void HandleRotate()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }
    }

    private void SetAnimatorVariables()
    {
        if (PlayerInputController.Instance.moveInputVector.magnitude < minMoveSpeed)
        {
            animator.SetFloat("moveInputX", 0);
            animator.SetFloat("moveInputZ", 0);
            animator.SetFloat("moveInputMagnitude", 0);
            return;
        }
        animator.SetFloat("moveInputX", PlayerInputController.Instance.moveInputVector.x);
        animator.SetFloat("moveInputZ", PlayerInputController.Instance.moveInputVector.z);
        animator.SetFloat("moveInputMagnitude", PlayerInputController.Instance.moveInputVector.magnitude);
    }

    private void MatchAnimationSpeedWithMoveSpeed()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName("Walk") || PlayerInputController.Instance.moveInputVector.magnitude < minMoveSpeed)
        {
            print("Speed = " + animator.speed);
            animator.speed = 1;
            return;
        }
        animator.speed = PlayerInputController.Instance.moveInputVector.magnitude;
    }
}
