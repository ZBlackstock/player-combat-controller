using UnityEngine;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    public bool isAttacking { get; private set; }
    [SerializeField] private float attackInputRememberTime = 1f;
    [SerializeField] private List<AttackInput> attackInputs = new List<AttackInput>();
    private AttackInput nextAttack = null;
    [SerializeField] private PlayerAttackCollision playerAttackCollision;

    private void Start()
    {
        AttackInput attackRight = new AttackInput("attackRight");
        AttackInput attackLeft = new AttackInput("attackLeft");
        AttackInput attackUp = new AttackInput("attackUp");
        AttackInput attackDown = new AttackInput("attackDown");
        AttackInput roll = new AttackInput("roll");
        attackInputs.Add(attackRight);
        attackInputs.Add(attackLeft);
        attackInputs.Add(attackUp);
        attackInputs.Add(attackDown);
        attackInputs.Add(roll);
    }

    void Update()
    {
        DecrementTimers();
        CheckInputs();
        AssignNextAttack();
        SetAnimatorVariables();
    }

    private void SetAnimatorVariables()
    {
        if (PlayerController.Instance.animatorClipInfo.Length == 0)
        {
            return;
        }

        isAttacking = PlayerController.Instance.animatorClipInfo[0].clip.name.Contains("ttack") && PlayerController.Instance.animatorStateInfo.normalizedTime < 0.8f;
        PlayerController.Instance.animator.SetBool("isAttacking", isAttacking);
        if (isAttacking == false && !PlayerController.Instance.IsRolling() && !playerAttackCollision.IsDisregardListEmpty())
        {
            playerAttackCollision.ClearDisregardList();
        }
    }

    private void CheckInputs()
    {
        if (PlayerInputController.Instance.attackRight)
        {
            attackInputs[0].inputRememberTimer = attackInputRememberTime; // hardcoded index for now, should change
        }
        else if (PlayerInputController.Instance.attackLeft)
        {
            attackInputs[1].inputRememberTimer = attackInputRememberTime;
        }
        else if (PlayerInputController.Instance.attackUp)
        {
            attackInputs[2].inputRememberTimer = attackInputRememberTime;
        }
        else if (PlayerInputController.Instance.attackDown)
        {
            attackInputs[3].inputRememberTimer = attackInputRememberTime;
        }
        else if (PlayerInputController.Instance.roll)
        {
            attackInputs[4].inputRememberTimer = attackInputRememberTime;
        }
    }

    // Handles queue of upcoming attacks
    private void AssignNextAttack()
    {
        if (!isAttacking) // can the player attack?
        {
            for (int i = 0; i < attackInputs.Count; i++) // Now figure out what attack to do
            {
                if (attackInputs[i].inputRememberTimer > 0)
                {
                    if (attackInputs[i] == nextAttack)
                    {
                        continue;
                    }
                    else if (nextAttack == null || nextAttack.inputRememberTimer > attackInputs[i].inputRememberTimer)
                    {
                        nextAttack = attackInputs[i]; // reassign to closest upcoming attack (smaller the number, higher the priority in queue)
                    }
                }
            }

            for (int i = 0; i < attackInputs.Count; i++) // Set attack animation bools
            {
                if (nextAttack == null)
                {
                    break;
                }
                else
                {
                    if (attackInputs[i] == nextAttack)
                    {
                        PlayerController.Instance.animator.SetBool(attackInputs[i].animatorBoolName, true);
                        attackInputs[i].inputRememberTimer = -1;
                        nextAttack = null;
                    }
                    else
                    {
                        PlayerController.Instance.animator.SetBool(attackInputs[i].animatorBoolName, false);
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < attackInputs.Count; i++) // Set attack animation bools
            {
                PlayerController.Instance.animator.SetBool(attackInputs[i].animatorBoolName, false);
            }
        }
    }

    private void DecrementTimers()
    {
        for (int i = 0; i < attackInputs.Count; i++)
        {
            if (attackInputs[i].inputRememberTimer > 0)
            {
                attackInputs[i].inputRememberTimer -= Time.deltaTime;
            }
            else if (attackInputs[i].inputRememberTimer == -1)
            {
                continue;
            }
            else
            {
                attackInputs[i].inputRememberTimer = -1;
            }
        }
    }
}

[System.Serializable]
public class AttackInput
{
    public string animatorBoolName;
    public float inputRememberTimer;

    public AttackInput(string animatorBoolName)
    {
        this.animatorBoolName = animatorBoolName;
    }
}

