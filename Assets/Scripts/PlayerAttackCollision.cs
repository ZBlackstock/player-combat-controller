using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PlayerAttackCollision : MonoBehaviour
{
    [SerializeField] private List<Enemy> enemiesToDisregard = new List<Enemy>();
    private Vector3 firstContactPoint; // initial collision point with enemy
    private Vector3 currentContactPoint; // current collision point with enemy
    [SerializeField] private float hitConnectDuration; // should be same as enemy stagger duration
    [SerializeField] private float parryConnectDuration; // should be same as enemy stagger duration
    public int attackDamage = 2;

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

        firstContactPoint = currentContactPoint;
        enemy.RecieveHit(firstContactPoint, attackDamage);
    }

    private Coroutine handleHitConnect;
    private Coroutine handleParryConnect;

    public void PlayHitSlashFX(Enemy enemy)
    {
        StartCoroutine(PlayHitSlashFXSequence(enemy));
    }

    public void PlaySparksSlashFX(Enemy enemy)
    {
        StartCoroutine(PlaySparksSlashFXSequence(enemy));
    }

    private IEnumerator PlayHitSlashFXSequence(Enemy enemy)
    {
        yield return null;
        yield return null;
        yield return null;
        enemy.PlayHitSlashFX(firstContactPoint, currentContactPoint);
    }

    private IEnumerator PlaySparksSlashFXSequence(Enemy enemy)
    {
        yield return null;
        yield return null;
        yield return null;
        enemy.fx.PlaySwordSparks_Slash(firstContactPoint, currentContactPoint);
        enemy.enemyAttackCollision.FailedParrySFX();
    }

    public void SuccessfulHitConnect()
    {
        if (handleHitConnect != null)
        {
            StopCoroutine(handleHitConnect);
        }
        handleHitConnect = StartCoroutine(HandleSuccessfulHitConnect());
    }

    public void SuccessfulParryConnect()
    {
        if (handleParryConnect != null)
        {
            StopCoroutine(handleParryConnect);
        }
        handleParryConnect = StartCoroutine(HandleSuccessfulParryConnect());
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

    private IEnumerator HandleSuccessfulParryConnect()
    {
        PlayerController.Instance.rb.constraints = RigidbodyConstraints.FreezeAll;
        PlayerController.Instance.playerFX.PlayParryFX();
        PlayerController.Instance.animator.speed = 0;
        float timer = 0;
        while (timer < parryConnectDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        PlayerController.Instance.animator.speed = 1;
        PlayerController.Instance.rb.constraints = RigidbodyConstraints.None | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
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
