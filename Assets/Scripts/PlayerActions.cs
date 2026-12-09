using UnityEngine;
using System.Collections.Generic;

public class PlayerActions : MonoBehaviour
{
    public bool isAttacking { get; private set; }
    [SerializeField] private float actionInputRememberTime = 1f;
    [SerializeField] private List<ActionInput> actionInputs = new List<ActionInput>();
    private ActionInput nextAttack = null;
    [SerializeField] private PlayerAttackCollision playerAttackCollision;
    private bool isInAction;

    private void Start()
    {
        ActionInput attackRight = new ActionInput("attackRight");
        ActionInput attackLeft = new ActionInput("attackLeft");
        ActionInput attackUp = new ActionInput("attackUp");
        ActionInput attackDown = new ActionInput("attackDown");
        ActionInput roll = new ActionInput("roll");
        actionInputs.Add(attackRight);
        actionInputs.Add(attackLeft);
        actionInputs.Add(attackUp);
        actionInputs.Add(attackDown);
        actionInputs.Add(roll);
    }

    void Update()
    {
        if (PlayerController.Instance.isDead)
        {
            return;
        }
        DecrementTimers();
        CheckInputs();
        AssignNextAction();
        SetAnimatorVariables();
        isInAction = isAttacking || PlayerController.Instance.IsRolling();
    }

    private void SetAnimatorVariables()
    {
        try
        {
            isAttacking = PlayerController.Instance.animatorClipInfo[0].clip.name.Contains("ttack") && PlayerController.Instance.animatorStateInfo.normalizedTime < 0.8f;
            PlayerController.Instance.animator.SetBool("isAttacking", isAttacking);
            if (!isAttacking && !playerAttackCollision.IsDisregardListEmpty())
            {
                //playerAttackCollision.ClearDisregardList();
            }
        }
        catch
        {

        }
  
    }

    private void CheckInputs()
    {
        if (PlayerInputController.Instance.attackRight)
        {
            actionInputs[0].inputRememberTimer = actionInputRememberTime; // hardcoded index for now, should change
        }
        else if (PlayerInputController.Instance.attackLeft)
        {
            actionInputs[1].inputRememberTimer = actionInputRememberTime;
        }
        else if (PlayerInputController.Instance.attackUp)
        {
            actionInputs[2].inputRememberTimer = actionInputRememberTime;
        }
        else if (PlayerInputController.Instance.attackDown)
        {
            actionInputs[3].inputRememberTimer = actionInputRememberTime;
        }
        else if (PlayerInputController.Instance.roll)
        {
            actionInputs[4].inputRememberTimer = actionInputRememberTime;
            print("roll");
        }
    }

    // Handles queue of upcoming attacks
    private void AssignNextAction()
    {
        if (!isInAction) // can the player attack?
        {
            for (int i = 0; i < actionInputs.Count; i++) // Now figure out what attack to do
            {
                if (actionInputs[i].inputRememberTimer > 0)
                {
                    if (actionInputs[i] == nextAttack)
                    {
                        continue;
                    }
                    else if (nextAttack == null || nextAttack.inputRememberTimer > actionInputs[i].inputRememberTimer)
                    {
                        nextAttack = actionInputs[i]; // reassign to closest upcoming attack (smaller the number, higher the priority in queue)
                    }
                }
            }

            for (int i = 0; i < actionInputs.Count; i++) // Set attack animation bools
            {
                if (nextAttack == null)
                {
                    break;
                }
                else
                {
                    if (actionInputs[i] == nextAttack)
                    {
                        PlayerController.Instance.animator.SetBool(actionInputs[i].animatorBoolName, true);
                        actionInputs[i].inputRememberTimer = -1;
                        nextAttack = null;
                    }
                    else
                    {
                        PlayerController.Instance.animator.SetBool(actionInputs[i].animatorBoolName, false);
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < actionInputs.Count; i++) // Set attack animation bools
            {
                PlayerController.Instance.animator.SetBool(actionInputs[i].animatorBoolName, false);
            }
        }
    }

    private void DecrementTimers()
    {
        for (int i = 0; i < actionInputs.Count; i++)
        {
            if (actionInputs[i].inputRememberTimer > 0)
            {
                actionInputs[i].inputRememberTimer -= Time.deltaTime;
            }
            else if (actionInputs[i].inputRememberTimer == -1)
            {
                continue;
            }
            else
            {
                actionInputs[i].inputRememberTimer = -1;
            }
        }
    }
}

[System.Serializable]
public class ActionInput
{
    public string animatorBoolName;
    public float inputRememberTimer;

    public ActionInput(string animatorBoolName)
    {
        this.animatorBoolName = animatorBoolName;
    }
}

