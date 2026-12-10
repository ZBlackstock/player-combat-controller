using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class EnemyAttackCollision : MonoBehaviour
{
    [SerializeField] private List<PlayerController> playersToDisregard = new List<PlayerController>();
    private Vector3 firstContactPoint; // initial collision point with enemy
    private Vector3 currentContactPoint; // current collision point with enemy
    [SerializeField] private float hitConnectDuration; // should be same as enemy stagger duration
    public int attackDamage = 20;
    [SerializeField] private Enemy enemy;
    public bool isAttacking;
    public bool ignorePlayerParries; // true after main body of attack is done, attacking in this period will end the attack animation and transition stright to a block

    // Allow player to parry if in attack animation and !ignoreparry
    public enum EnemyAttackType { Left, Right, Up, Down, None }
    public EnemyAttackType currentEnemyAttackType;

    private void Update()
    {
        try
        {
            isAttacking = enemy.animator.GetBool("attackLeft") || enemy.animator.GetBool("attackRight")
                || enemy.animator.GetBool("attackUp") || enemy.animator.GetBool("attackDown");
            enemy.animator.SetBool("isAttacking", isAttacking);

            if (!isAttacking && !IsDisregardListEmpty())
            {
                ClearDisregardList();
            }
        }
        catch
        {

        }

    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            if (PlayerController.Instance == null)
            {
                return;
            }
            currentContactPoint = col.ClosestPoint(transform.position);
            HandleCollisionWithPlayer();
        }
    }

    private void OnTriggerStay(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            if (PlayerController.Instance == null)
            {
                return;
            }
            currentContactPoint = col.ClosestPoint(transform.position);
        }
    }

    ////////////////////////////////////////////////////////////

    private void HandleCollisionWithPlayer()
    {
        if (PlayerController.Instance.isDead)
        {
            enemy.playMaker.SendEvent("PlayerDead");
            enemy.animator.SetBool("playerDead", true);
            return;
        }
        if (!playersToDisregard.Contains(PlayerController.Instance))
        {
            playersToDisregard.Add(PlayerController.Instance);
        }
        else
        {
            return;
        }

        firstContactPoint = currentContactPoint;

        //Parry or deal damage?
        if (PlayerController.Instance.playerParryManager.playerWithinParryWindow)
        {
            //Is correct parry?
            HandlePlayerParryCollision(PlayerController.Instance.playerParryManager.currentParryType, currentEnemyAttackType);
        }
        else // Not parrying, deal damage
        {
            PlayerRecieveHit();
        }
    }

    private void PlayerRecieveHit()
    {
        PlayerController.Instance.RecieveHit(firstContactPoint, attackDamage, transform.position);
        StopCoroutine(HandleHitConnect());
        StartCoroutine(HandleHitConnect());
        StartCoroutine(PlaySlashFX());
    }

    private void HandlePlayerParryCollision(PlayerParryManager.ParryType playerParryType, EnemyAttackType enemyAttackType)
    {
        if (enemyAttackType == EnemyAttackType.None)
        {
            print("enemy attack type is None. This is not good");
            return;
        }

        switch (playerParryType)
        {
            case PlayerParryManager.ParryType.Left:
                if (enemyAttackType != EnemyAttackType.Left)
                {
                    PlayerRecieveHit();
                    return;
                }
                break;
            case PlayerParryManager.ParryType.Right:
                if (enemyAttackType != EnemyAttackType.Right)
                {
                    PlayerRecieveHit();
                    return;
                }
                break;
            case PlayerParryManager.ParryType.Up:
                if (enemyAttackType != EnemyAttackType.Down)
                {
                    PlayerRecieveHit();
                    return;
                }
                break;
            case PlayerParryManager.ParryType.Down:
                if (enemyAttackType != EnemyAttackType.Up)
                {
                    PlayerRecieveHit();
                    return;
                }
                break;
        }

        // Successful parry!
       // enemy.FX.PlayParryFX();
        enemy.ParriedByPlayer();
        PlayerController.Instance.rb.linearVelocity = Vector3.zero;
    }

    private IEnumerator PlaySlashFX()
    {
        yield return null;
        yield return null;
        yield return null;
        PlayerController.Instance.PlaySlashFX(firstContactPoint, currentContactPoint);
    }

    private IEnumerator HandleHitConnect()
    {
        yield return null;
        // Nothing in here yet
    }

    ////////////////////////////////////////////////////////////

    public void ClearDisregardList()
    {
        playersToDisregard = new List<PlayerController>();
    }

    public bool IsDisregardListEmpty()
    {
        return playersToDisregard.Count == 0;
    }
}
