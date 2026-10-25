using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float staggerForce;
    [SerializeField] private float staggerDuration;
    public bool isStaggered { get; private set; }

    public void Stagger()
    {
        if (isStaggered)
        {
            return;
        }

        StartCoroutine(StaggerSequence());
    }

    public IEnumerator StaggerSequence()
    {
        isStaggered = true;

        Vector3 force = (rb.position - PlayerController.Instance.rb.position).normalized * staggerForce;
        force.y = 0;
        rb.AddForce(force, ForceMode.Impulse);

        float timer = 0;
        while (timer < staggerDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        isStaggered = false;
    }
}
