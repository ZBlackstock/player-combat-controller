using UnityEngine;

public class PlayerParryCollider : MonoBehaviour
{
    public PlayerParryManager playerParryManager;

    private void OnEnable()
    {
        playerParryManager.playerWithinParryWindow = true;
        PlayerController.Instance.playerAttackCollision.ClearDisregardList();
    }

    private void OnDisable()
    {
        playerParryManager.playerWithinParryWindow = false;
    }
}
