using UnityEngine;
using System.Collections;
using PlayMaker;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int healthMax = 100;
    [SerializeField] private int healthCurrent;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private float staggerForce;
    [SerializeField] private float staggerDuration;
    [SerializeField] private float parryKnockbackForce;
    [SerializeField] private float parryHaltDuration;
    public bool isStaggered { get; private set; }
    public bool isParried { get; private set; }
    public bool recievedHit; // 1 frame hit check
    [SerializeField] public PlayMakerFSM playMaker;
    [SerializeField] private float agroRangeDefault;
    [SerializeField] private float agroRangeExtended;
    [SerializeField] private float attackRangeDefault;
    [SerializeField] private float attackRangeExtended;
    [SerializeField] private float tooCloseRangeDefault;
    [SerializeField] private float tooCloseRangeExtended;
    [SerializeField] private float distanceFromPlayer;
    [SerializeField] private float hoverTimer;
    public FX fx;
    public Animator animator;
    public AnimatorStateInfo animatorStateInfo { get; private set; }
    public AnimatorClipInfo[] animatorClipInfo { get; private set; }
    public bool isOpenToAttack;
    public EnemyAttackCollision enemyAttackCollision;
    public AudioSource audioSource;

    private void Start()
    {
        healthCurrent = healthMax;
    }

    private Coroutine staggerSequence;
    private Coroutine parriedSequence;

    public void RecieveHit(Vector3 contactPoint, int damage)
    {
        if (isStaggered)
        {
            return;
        }

        if (isOpenToAttack)
        {
            PlayerController.Instance.playerAttackCollision.SuccessfulHitConnect();
            TakeDamage(damage);
            fx.PlayHitFX_Burst(contactPoint);
            PlayerController.Instance.playerAttackCollision.PlayHitSlashFX(this);
            recievedHit = true;
            playMaker.SendEvent("RecieveHit");
            if (staggerSequence != null)
            {
                StopCoroutine(staggerSequence);
            }
            if (parriedSequence != null)
            {
                StopCoroutine(parriedSequence);
            }
            staggerSequence = StartCoroutine(StaggerSequence());
        }
        else if (!isParried && (!enemyAttackCollision.isAttacking || enemyAttackCollision.isAttacking && enemyAttackCollision.ignorePlayerParries))
        {
            fx.PlayBlockFX();
            playMaker.SendEvent("BlockAttack"); // this is getting called when enemy parried, hit, and finished staggering
            PlayerController.Instance.BlockHit(contactPoint, transform.position);
            PlayerController.Instance.playerAttackCollision.PlaySparksSlashFX(this);
        }
    }

    public void PlayHitSlashFX(Vector3 contactPoint, Vector3 lookAt)
    {
        fx.PlayHitFX_Slash(contactPoint, lookAt);
    }

    public void ParriedByPlayer()
    {
        isParried = true;
        playMaker.SendEvent("Parried");
        if (parriedSequence != null)
        {
            StopCoroutine(parriedSequence);
        }
        parriedSequence = StartCoroutine(ParriedSequence());
        PlayerController.Instance.playerAttackCollision.SuccessfulParryConnect();
    }

    public IEnumerator StaggerSequence()
    {
        isParried = false;
        animator.speed = 1;
        isStaggered = true;
        animator.SetBool("stagger", true);
        isOpenToAttack = false;
        animator.SetBool("parried", false);

        Vector3 force = (rb.position - PlayerController.Instance.rb.position).normalized * staggerForce;
        force.y = 0;
        rb.AddForce(force, ForceMode.Impulse);

        yield return null;
        yield return new WaitUntil(() => !animator.IsInTransition(0));

        animator.speed = 0;
        fx.SetMaterialHit();

        float timer = 0;
        while (timer < staggerDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        animator.speed = 1;
        fx.SetMaterialDefault();
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8f);

        isStaggered = false;
        animator.SetBool("stagger", false);
    }

    public IEnumerator ParriedSequence()
    {
        animator.speed = 1;
        animator.SetBool("parried", true);

        rb.linearVelocity = Vector3.zero;
        Vector3 force = (rb.position - PlayerController.Instance.rb.position);
        force.y = 0;
        force = force.normalized * parryKnockbackForce;
        rb.AddForce(force, ForceMode.Impulse);

        yield return null;
        yield return new WaitUntil(() => !animator.IsInTransition(0));

        animator.speed = 0;

        float timer = 0;
        while (timer < parryHaltDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        animator.speed = 1;

        isOpenToAttack = true;
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8f);

        isOpenToAttack = false;
        animator.SetBool("parried", false);
        isParried = false;
    }

    private void Update()
    {
        recievedHit = false;
        distanceFromPlayer = Vector3.Distance(PlayerController.Instance.transform.position, transform.position);

        CheckAgroRange();
        CheckAttackRange();
        CheckTooCloseRange();
        SetPlayMakerVariables();
        SetAnimatorVariables();
    }

    private void SetPlayMakerVariables()
    {
        playMaker.FsmVariables.GetFsmVector3("right").Value = (transform.right + (transform.forward / 8));
        playMaker.FsmVariables.GetFsmVector3("left").Value = (-transform.right + (transform.forward / 8));
        playMaker.FsmVariables.GetFsmVector3("back").Value = -transform.forward;
    }

    private void SetAnimatorVariables()
    {
        animatorClipInfo = animator.GetCurrentAnimatorClipInfo(0);
        animatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
    }

    private void CheckAgroRange()
    {
        if (playMaker.FsmVariables.GetFsmBool("IsAgro").Value == true) //is agroed, use extended range
        {
            if (distanceFromPlayer < agroRangeExtended)
            {
                playMaker.SendEvent("WithinAgroRange");
            }
            else
            {
                playMaker.SendEvent("NotInAgroRange");
            }
        }
        else //not agroed, use default range
        {
            if (distanceFromPlayer < agroRangeDefault)
            {
                playMaker.SendEvent("WithinAgroRange");
            }
            else
            {
                playMaker.SendEvent("NotInAgroRange");
            }
        }
    }

    private void CheckAttackRange()
    {
        if (playMaker.FsmVariables.GetFsmBool("InAttackRange").Value == true) // use extended range
        {
            if (distanceFromPlayer < attackRangeExtended)
            {
                playMaker.SendEvent("InAttackRange");
            }
            else
            {
                playMaker.SendEvent("NotInAttackRange");
            }
        }
        else //use default range
        {
            if (distanceFromPlayer < attackRangeDefault)
            {
                playMaker.SendEvent("InAttackRange");
            }
            else
            {
                playMaker.SendEvent("NotInAttackRange");
            }
        }
    }

    private void CheckTooCloseRange()
    {
        if (playMaker.FsmVariables.GetFsmBool("InTooCloseRange").Value == true) // use extended range
        {
            if (distanceFromPlayer < tooCloseRangeExtended)
            {
                playMaker.SendEvent("TooClose");
            }
            else
            {
                playMaker.SendEvent("NotTooClose");
            }
        }
        else //use default range
        {
            if (distanceFromPlayer < tooCloseRangeDefault)
            {
                playMaker.SendEvent("TooClose");
            }
            else
            {
                playMaker.SendEvent("NotTooClose");
            }
        }
    }

    public void TakeDamage(int damage)
    {
        fx.PlayHitSound();
        healthCurrent -= damage;
        if (healthCurrent <= 0)
        {
            KillEnemy();
        }
    }

    private void KillEnemy()
    {
        fx.PlayDeathFX();
        playMaker.SendEvent("Death");
        rb.constraints = RigidbodyConstraints.FreezeAll;
        FindFirstObjectByType<CameraLockOn>().enemyDead = true;
        audioSource.Play();
    }
}
