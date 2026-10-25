using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PlayerAttackCollision : MonoBehaviour
{
    [SerializeField] private List<Enemy> enemiesToDisregard = new List<Enemy>();
    [SerializeField] private float hitConnectDuration = 0.1f;

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Enemy"))
        {
            Enemy enemy = col.GetComponentInParent<Enemy>();
            if (enemy == null)
            {
                return;
            }
            HandleCollisionWithEnemy(enemy);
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

        enemy.Stagger();
        StopCoroutine(HandleHitConnect());
        StartCoroutine(HandleHitConnect());
    }

    private IEnumerator HandleHitConnect()
    {
        yield return null;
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
