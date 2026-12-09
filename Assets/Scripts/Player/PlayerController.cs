using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    public Rigidbody rb;
    private float currentMoveSpeed;
    [SerializeField] private float jogSpeed;
    [SerializeField] private float runSpeed;
    private float minMoveSpeedCurrent;
    [SerializeField] private float minMoveSpeedDefault;
    [SerializeField] private float minMoveSpeedLowered; // game feel, lowers slightly once player is moving.
    private Camera mainCamera;
    [field: SerializeField] public Animator animator { get; private set; }
    [field: SerializeField] public CameraLockOn cameraLockOn { get; private set; }
    [field: SerializeField] public UI_LockOnVisual lockOnUI { get; private set; }
    private bool runToggled;
    [SerializeField] private float turnSpeed = 10f;
    [SerializeField] private PlayerActions playerActions;

    public AnimatorStateInfo animatorStateInfo { get; private set; }
    public AnimatorClipInfo[] animatorClipInfo { get; private set; }

    [SerializeField] private float staggerForce;
    [SerializeField] private float staggerDuration;

    [SerializeField] private float knockbackForce;
    [SerializeField] private float knockbackDuration;
    public bool isStaggered { get; private set; }
    [field: SerializeField] public PlayerHealth playerHealth { get; private set; }
    [field: SerializeField] public FX playerFX { get; private set; }
    [field: SerializeField] public PlayerAttackCollision playerAttackCollision { get; private set; }
    [field: SerializeField] public PlayerParryManager playerParryManager { get; private set; }
    [field: SerializeField] public bool isDead;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        rb = GetComponent<Rigidbody>();
        mainCamera = FindFirstObjectByType<Camera>();
    }

    private void Start()
    {
        currentMoveSpeed = jogSpeed;
    }

    private void Update()
    {
        SetAnimatorVariables();
        HandleRun();
    }

    private void FixedUpdate()
    {
        rb.angularVelocity = Vector3.zero;
        HandleMovement();
        HandleRotate();
    }

    private void HandleMovement()
    {
        if (playerActions.isAttacking || IsRolling() || isStaggered || isDead)
        {
            return;
        }


        if (PlayerInputController.Instance.moveInputVector.magnitude > minMoveSpeedCurrent)
        {
            float cameraHeading = mainCamera.transform.eulerAngles.y;
            Quaternion controlRotation = Quaternion.Euler(0, cameraHeading, 0);
            Vector3 leftStickInputRelative = controlRotation * PlayerInputController.Instance.moveInputVector;
            Vector3 targetVelocity = leftStickInputRelative * currentMoveSpeed;
            targetVelocity.y = rb.linearVelocity.y;
            rb.linearVelocity = targetVelocity;
            minMoveSpeedCurrent = minMoveSpeedLowered;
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

    private void HandleRun()
    {
        if (PlayerInputController.Instance.moveInputVector.magnitude < minMoveSpeedCurrent)
        {
            runToggled = false;
            currentMoveSpeed = jogSpeed;
        }
        else
        {
            if (PlayerInputController.Instance.run)
            {
                runToggled = !runToggled;
                currentMoveSpeed = runToggled ? runSpeed : jogSpeed;
            }
        }
    }

    private void HandleRotate()
    {
        if (cameraLockOn.isLockedOn)
        {
            try
            {
                Vector3 lookDir = cameraLockOn.lockOnTarget.position - transform.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.0001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(lookDir, Vector3.up);
                    if (!runToggled && !IsRolling())
                    {
                        rb.MoveRotation(targetRot);
                    }
                }
                if (!runToggled && !IsRolling())
                {
                    return;
                }
            }
            catch
            {

            }

        }
        // Not locked on
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            Vector3 flatVel = rb.linearVelocity;
            flatVel.y = 0f;
            if (flatVel.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(flatVel, Vector3.up);
                rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRot, turnSpeed));
            }
        }
    }

    private void SetAnimatorVariables()
    {
        if (isDead)
        {
            return;
        }
        animatorClipInfo = animator.GetCurrentAnimatorClipInfo(0);
        animatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);

        animator.SetBool("isLockedOn", cameraLockOn.isLockedOn);
        animator.SetBool("run", runToggled);
        animator.SetBool("isRolling", IsRolling());

        // Not moving check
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

    public bool IsRolling()
    {
        if (animatorClipInfo == null)
        {
            animatorClipInfo = animator.GetCurrentAnimatorClipInfo(0);
        }
        if (animatorClipInfo.Length == 0)
        {
            return false;
        }
        return animatorClipInfo[0].clip.name.Contains("Roll") && animatorStateInfo.normalizedTime < 0.8f;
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
            animator.speed = Mathf.Clamp(PlayerInputController.Instance.moveInputVector.magnitude / 2, 0, 1);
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

    private Coroutine knockbackSequence = null;
    private Coroutine staggerSequence = null;
    public void BlockHit(Vector3 contactPoint, Vector3 enemyPos)
    {
        playerHealth.recievedHit = true;
        this.enemyPos = enemyPos;
        if (knockbackSequence != null)
        {
            StopCoroutine(knockbackSequence);
        }
        knockbackSequence = StartCoroutine(KnockbackSequence());
    }

    public void RecieveHit(Vector3 contactPoint, int damage, Vector3 enemyPos)
    {
        playerHealth.TakeDamage(damage);
        playerFX.PlayHitFX_Burst(contactPoint);
        playerHealth.recievedHit = true;
        this.enemyPos = enemyPos;

        if (staggerSequence != null)
        {
            StopCoroutine(staggerSequence);
        }
        staggerSequence = StartCoroutine(StaggerSequence());
    }
    private Vector3 enemyPos;

    public IEnumerator StaggerSequence()
    {
        isStaggered = true;
        animator.SetBool("stagger", true);

        Vector3 force = (rb.position - enemyPos).normalized * staggerForce;
        force.y = 0;
        rb.AddForce(force, ForceMode.Impulse);

        yield return null;
        yield return new WaitUntil(() => !animator.IsInTransition(0));

        animator.speed = 0;
        playerFX.SetMaterialHit();

        float timer = 0;
        while (timer < staggerDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        animator.speed = 1;
        playerFX.SetMaterialDefault();
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.6f);

        isStaggered = false;
        animator.SetBool("stagger", false);
    }

    public IEnumerator KnockbackSequence()
    {
        isStaggered = true;
        animator.SetBool("stagger", true);

        Vector3 force = (rb.position - enemyPos);
        force.y = 0;
        force = (force.normalized) * knockbackForce;

        rb.linearVelocity = Vector3.zero;

        yield return null;
        rb.AddForce(force, ForceMode.Impulse);
        yield return new WaitUntil(() => !animator.IsInTransition(0));
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.6f);

        isStaggered = false;
        animator.SetBool("stagger", false);
    }

    public void PlaySlashFX(Vector3 contactPoint, Vector3 lookAt)
    {
        playerFX.PlayHitFX_Slash(contactPoint, lookAt);
    }
}
