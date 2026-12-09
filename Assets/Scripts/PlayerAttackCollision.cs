using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PlayerAttackCollision : MonoBehaviour
{
    [SerializeField] private List<Enemy> enemiesToDisregard = new List<Enemy>();
    private Vector3 firstContactPoint; // initial collision point with enemy
    private Vector3 currentContactPoint; // current collision point with enemy
    [SerializeField] private float hitConnectDuration; // should be same as enemy stagger duration
    public int attackDamage = 2;
    public PlayerParryManager parryTimingManager;

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Enemy"))
        {
            Enemy enemy = col.GetComponentInParent<Enemy>();
            if (enemy == null)
            {
                return;
            }
            currentContactPoint = col.ClosestPoint(transform.position);
            HandleCollisionWithEnemy(enemy);
        }
    }

    private void OnTriggerStay(Collider col)
    {
        if (col.CompareTag("Enemy"))
        {
            Enemy enemy = col.GetComponentInParent<Enemy>();
            if (enemy == null)
            {
                return;
            }
            currentContactPoint = col.ClosestPoint(transform.position);
        }
    }

    ////////////////////////////////////////////////////////////

    private void HandleCollisionWithEnemy(Enemy enemy)
    {
        if (!enemiesToDisregard.Contains(enemy))
        {
            enemiesToDisregard.Add(enemy);
        }
        else
        {
            return;
        }
        print("CONTACT");
        firstContactPoint = currentContactPoint;
        enemy.RecieveHit(firstContactPoint, attackDamage);     
        StartCoroutine(PlaySlashFX(enemy));
    }

    private Coroutine handleHitConnect;

    private IEnumerator PlaySlashFX(Enemy enemy)
    {
        yield return null;
        yield return null;
        yield return null;
        enemy.PlaySlashFX(firstContactPoint, currentContactPoint);
    }

    public void SuccessfulHitConnect()
    {
        if (handleHitConnect != null)
        {
            StopCoroutine(handleHitConnect);
        }
        handleHitConnect = StartCoroutine(HandleSuccessfulHitConnect());
    }

    private IEnumerator HandleSuccessfulHitConnect()
    {
        PlayerController.Instance.animator.speed = 0;
        float timer = 0;
        while (timer < hitConnectDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        PlayerController.Instance.animator.speed = 1;

        // handle IK
    }

    ////////////////////////////////////////////////////////////

    public void ClearDisregardList()
    {
        enemiesToDisregard = new List<Enemy>();
    }

    public bool IsDisregardListEmpty()
    {
        return enemiesToDisregard.Count == 0;
    }
}
