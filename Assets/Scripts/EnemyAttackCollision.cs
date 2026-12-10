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
    public bool canBlock;
    public bool ignorePlayerParries; // true after main body of attack is done, attacking in this period will end the attack animation and transition stright to a block
    [SerializeField] private AudioClip parryFail0, parryFail1, parrySuccess;
    [SerializeField] private AudioSource audioSource;
    // Allow player to parry if in attack animation and !ignoreparry
    public enum EnemyAttackType { Left, Right, Up, Down, None }
    public EnemyAttackType currentEnemyAttackType;

    private void Update()
    {
        isAttacking = enemy.animator.GetBool("attackLeft") || enemy.animator.GetBool("attackRight")
              || enemy.animator.GetBool("attackUp") || enemy.animator.GetBool("attackDown");
        
        try
        {
            if (enemy.playMaker.FsmVariables.GetFsmBool("ClearDisregardList").Value == true)
            {
                ClearDisregardList();
                enemy.playMaker.FsmVariables.GetFsmBool("ClearDisregardList").Value = false;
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
            PlayerRecieveHit(false);
        }
    }

    private void PlayerRecieveHit(bool failedParry)
    {
        PlayerController.Instance.RecieveHit(firstContactPoint, attackDamage, transform.position);
        StopCoroutine(HandleHitConnect());
        StartCoroutine(HandleHitConnect());
        StartCoroutine(PlaySlashFX());

        if (failedParry)
        {
            enemy.fx.PlayBlockFX();
            FailedParrySFX();
        }
    }

    public void FailedParrySFX()
    {
        bool random = Random.value > 0.5f;
        if (random)
        {
            audioSource.clip = parryFail0;
        }
        else
        {
            audioSource.clip = parryFail1;
        }
        audioSource.pitch = Random.Range(1f, 1.1f);
        audioSource.Play();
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
                    PlayerRecieveHit(true);
                    return;
                }
                break;
            case PlayerParryManager.ParryType.Right:
                if (enemyAttackType != EnemyAttackType.Right)
                {
                    PlayerRecieveHit(true);
                    return;
                }
                break;
            case PlayerParryManager.ParryType.Up:
                if (enemyAttackType != EnemyAttackType.Down)
                {
                    PlayerRecieveHit(true);
                    return;
                }
                break;
            case PlayerParryManager.ParryType.Down:
                if (enemyAttackType != EnemyAttackType.Up)
                {
                    PlayerRecieveHit(true);
                    return;
                }
                break;
        }

        // Successful parry!
        print("Successful Parry");
        enemy.ParriedByPlayer();
        audioSource.clip = parrySuccess;
        audioSource.pitch = Random.Range(1f, 1.1f);
        audioSource.Play();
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
        print("CLEARING");
        playersToDisregard = new List<PlayerController>();
    }

    public bool IsDisregardListEmpty()
    {
        return playersToDisregard.Count == 0;
    }
}
