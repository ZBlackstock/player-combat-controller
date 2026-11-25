using UnityEngine;

public class EnemyFX : MonoBehaviour
{
    public GameObject hitFX;

    public void PlayHitFX(Vector3 contactPoint)
    {
        Instantiate(hitFX, contactPoint, Quaternion.identity);
    }
}
