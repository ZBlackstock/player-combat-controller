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
    [SerializeField] private float parryKnockbackDuration;
    public bool isStaggered { get; private set; }
    public bool recievedHit; // 1 frame hit check
    [SerializeField] private PlayMakerFSM playMaker;
    [SerializeField] private float agroRangeDefault;
    [SerializeField] private float agroRangeExtended;
    [SerializeField] private float attackRangeDefault;
    [SerializeField] private float attackRangeExtended;
    [SerializeField] private float tooCloseRangeDefault;
    [SerializeField] private float tooCloseRangeExtended;
    [SerializeField] private float distanceFromPlayer;
    [SerializeField] private float hoverTimer;
    [SerializeField] private FX FX;
    public Animator animator;
    public AnimatorStateInfo animatorStateInfo { get; private set; }
    public AnimatorClipInfo[] animatorClipInfo { get; private set; }
    public bool isOpenToAttack;
    public EnemyAttackCollision enemyAttackCollision;

    private void Start()
    {
        healthCurrent = healthMax;
    }

    public void RecieveHit(Vector3 contactPoint, int damage)
    {
        if (isOpenToAttack)
        {
            TakeDamage(damage);
            FX.PlayHitFX_Burst(contactPoint);
            recievedHit = true;
            playMaker.SendEvent("RecieveHit");
            StopCoroutine(StaggerSequence());
            StopCoroutine(ParriedSequence());
            StartCoroutine(StaggerSequence());
        }
        else if (!enemyAttackCollision.isAttacking)
        {
            playMaker.SendEvent("BlockAttack");
            PlayerController.Instance.BlockHit(contactPoint, transform.position);
        }
    }

    public void PlaySlashFX(Vector3 contactPoint, Vector3 lookAt)
    {
        FX.PlayHitFX_Slash(contactPoint, lookAt);
    }

    public void ParriedByPlayer()
    {
        playMaker.SendEvent("Parried");
        StopCoroutine(ParriedSequence());
        StartCoroutine(ParriedSequence());
    }

    public IEnumerator StaggerSequence()
    {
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
        FX.SetMaterialHit();

        float timer = 0;
        while (timer < staggerDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        animator.speed = 1;
        FX.SetMaterialDefault();
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8f);

        isStaggered = false;
        animator.SetBool("stagger", false);
    }

    public IEnumerator ParriedSequence()
    {
        isOpenToAttack = true;
        animator.SetBool("parried", true);

        Vector3 force = (rb.position - PlayerController.Instance.rb.position).normalized * parryKnockbackForce;
        force.y = 0;
        rb.AddForce(force, ForceMode.Impulse);

        yield return null;
        yield return new WaitUntil(() => !animator.IsInTransition(0));

        animator.speed = 0;

        float timer = 0;
        while (timer < parryKnockbackDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        animator.speed = 1;
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8f);

        isOpenToAttack = false;
        animator.SetBool("parried", false);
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
        healthCurrent -= damage;
        if (healthCurrent <= 0)
        {
            KillEnemy();
        }
    }

    private void KillEnemy()
    {
        FX.PlayDeathFX();
        Destroy(gameObject);
    }
}
