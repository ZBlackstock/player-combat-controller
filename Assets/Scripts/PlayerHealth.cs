using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [field: SerializeField] public int healthMax { get; private set; } = 100;
    [field: SerializeField] public int healthCurrent { get; private set; } = 100;
    [field: SerializeField] public bool recievedHit; // 1 frame check
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioSource audioSource;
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
        PlayerController.Instance.playerFX.PlayHitSound();
        healthCurrent -= damage;
        if (healthCurrent <= 0)
        {
            KillPlayer();
        }
    }

    private void KillPlayer()
    {
        audioSource.Play();
        PlayerController.Instance.isDead = true;
        PlayerController.Instance.animator.SetBool("death", true);
        PlayerController.Instance.playerFX.PlayDeathFX();
        PlayerController.Instance.rb.constraints = RigidbodyConstraints.FreezeAll;
        gameManager.ResetEncounter();
    }
}
