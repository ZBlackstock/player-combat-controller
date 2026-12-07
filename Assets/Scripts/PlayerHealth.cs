using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [field: SerializeField] public int healthMax { get; private set; } = 100;
    [field: SerializeField] public int healthCurrent { get; private set; } = 100;
    [field: SerializeField] public bool recievedHit; // 1 frame check

    void Start()
    {
        healthCurrent = healthMax;
    }

    void Update()
    {
        recievedHit = false;
    }

    public void TakeDamage(int damage)
    {
        healthCurrent -= damage;
        if (healthCurrent <= 0)
        {
            KillPlayer();
        }
    }

    private void KillPlayer()
    {
        PlayerController.Instance.playerFX.PlayDeathFX();
        Destroy(gameObject);
    }
}
