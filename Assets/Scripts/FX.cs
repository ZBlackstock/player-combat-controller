using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FX : MonoBehaviour
{
    public GameObject hitFX_Burst;
    public GameObject hitFX_Slash;
    public GameObject swordContactFX_Burst;
    public GameObject swordContactFX_Slash;
    public GameObject deathFX;
    [SerializeField] private SkinnedMeshRenderer bodySMR;
    [SerializeField] private SkinnedMeshRenderer jointsSMR;
    [SerializeField] private Material m_bodyDefault;
    [SerializeField] private Material m_jointsDefault;
    [SerializeField] private Material m_hit;
    [SerializeField] private ParticleSystem parryBurst;
    [SerializeField] private ParticleSystem blockBurst;
    [SerializeField] private AudioClip hit0;
    [SerializeField] private AudioClip hit1;
    [SerializeField] private AudioClip hit2;
    [SerializeField] private AudioSource audioSource;
    public AudioClip[] footsteps;
    public GameObject footstepsAudioObject;

    public void PlayHitFX_Burst(Vector3 contactPoint)
    {
        Instantiate(hitFX_Burst, contactPoint, Quaternion.identity);
    }

    public void PlayHitFX_Slash(Vector3 contactPoint, Vector3 lookAt)
    {
        try
        {
            GameObject FX = Instantiate(hitFX_Slash, contactPoint, Quaternion.identity);
            FX.transform.LookAt(lookAt, transform.up);
        }
        catch
        {

        }
    }

    public void PlaySwordSparks_Burst(Vector3 contactPoint)
    {
        Instantiate(swordContactFX_Burst, contactPoint, Quaternion.identity);
    }

    public void PlaySwordSparks_Slash(Vector3 contactPoint, Vector3 lookAt)
    {
        try
        {
            GameObject FX = Instantiate(swordContactFX_Slash, contactPoint, Quaternion.identity);
            FX.transform.LookAt(lookAt, transform.up);
        }
        catch
        {

        }
    }

    public void PlayDeathFX()
    {
        Instantiate(deathFX, transform.position, Quaternion.identity);
    }

    public void PlayParryFX()
    {
        parryBurst.Play();
    }

    public void PlayBlockFX()
    {
        blockBurst.Play();
    }

    public void SetMaterial(Material body, Material joints)
    {
        bodySMR.material = body;
        jointsSMR.material = joints;
    }

    public void SetMaterialHit()
    {
        bodySMR.material = m_hit;
        jointsSMR.material = m_hit;
    }

    public void SetMaterialDefault()
    {
        bodySMR.material = m_bodyDefault;
        jointsSMR.material = m_jointsDefault;
    }

    public void PlayHitSound()
    {
        int random = Random.Range(0, 3);
        switch (random)
        {
            case 0: audioSource.clip = hit0; break;
            case 1: audioSource.clip = hit1; break;
            case 2: audioSource.clip = hit2; break;
        }

        audioSource.pitch = Random.Range(1, 1.1f);
        audioSource.Play();
    }

    public void PlayRandomFootstepSound()
    {
        int i = Random.Range(0, footsteps.Length);
        AudioSource audio = footstepsAudioObject.AddComponent<AudioSource>();
        audio.clip = footsteps[i];
        audio.volume = 0.3f;
        audio.pitch = Random.Range(1, 1.1f);
        audio.Play();
        StartCoroutine(DestroyAudioSource(audio));
    }
    public IEnumerator DestroyAudioSource(AudioSource audioSource)
    {
        yield return new WaitForSeconds(5);
        Destroy(audioSource);
    }
}
