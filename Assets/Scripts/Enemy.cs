using UnityEngine;
using System.Collections;
using PlayMaker;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float staggerForce;
    [SerializeField] private float staggerDuration;
    public bool isStaggered { get; private set; }
    public bool recievedHit; // 1 frame hit check
    [SerializeField] private PlayMakerFSM playMaker;
    [SerializeField] private float agroRangeDefault;
    [SerializeField] private float agroRangeExtended;
    [SerializeField] private float attackRangeDefault;
    [SerializeField] private float attackRangeExtended;
    [SerializeField] private float distanceFromPlayer;
    [SerializeField] private float hoverTimer;

    public void RecieveHit()
    {
        if (isStaggered)
        {
            return;
        }

        recievedHit = true;
        playMaker.SendEvent("RecieveHit");
        StartCoroutine(StaggerSequence());
    }

    public IEnumerator StaggerSequence()
    {
        isStaggered = true;

        Vector3 force = (rb.position - PlayerController.Instance.rb.position).normalized * staggerForce;
        force.y = 0;
        rb.AddForce(force, ForceMode.Impulse);

        float timer = 0;
        while (timer < staggerDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        isStaggered = false;
    }

    private void Update()
    {
        recievedHit = false;
        distanceFromPlayer = Vector3.Distance(PlayerController.Instance.transform.position, transform.position);

        CheckAgroRange();
        CheckAttackRange();
        SetPlayMakerVariables();
    }

    private void SetPlayMakerVariables()
    {
        playMaker.FsmVariables.GetFsmVector3("right").Value = (transform.right +(transform.forward / 8));
        playMaker.FsmVariables.GetFsmVector3("left").Value = (-transform.right +(transform.forward / 8));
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
}
