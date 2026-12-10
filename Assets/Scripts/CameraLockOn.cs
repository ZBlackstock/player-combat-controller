using UnityEngine;
using System.Collections;

public class CameraLockOn : MonoBehaviour
{
    [SerializeField] private float lockOnDuration = 0.1f;
    public bool lockOnTargetAvailable;
    public bool lockOnToggled;
    private Coroutine currentCoroutine;
    public Transform lockOnTarget;
    private Vector3 targetPoint;
    public bool isLockedOn { get; private set; }
    public bool enemyDead;
    
    // autodetect and pick lock on targets

    void Update()
    {
        if (lockOnTarget != null)
        {
            targetPoint = new Vector3(lockOnTarget.position.x, lockOnTarget.position.y, lockOnTarget.position.z) - transform.position;
        }

        if (PlayerInputController.Instance != null && PlayerInputController.Instance.lockOn)
        {
            if (lockOnTargetAvailable)
            {
                SetLockOn(!lockOnToggled);
            }
            else
            {
                ResetCamera();
            }
        }
    }

    private void LateUpdate()
    {
        if (PlayerController.Instance.isDead || enemyDead)
        {
            SetLockOn(false);
            return;
        }

        try
        {
            if (lockOnToggled && currentCoroutine == null)
            {
                targetPoint = new Vector3(lockOnTarget.position.x, lockOnTarget.position.y, lockOnTarget.position.z) - transform.position;
                transform.rotation = Quaternion.LookRotation(targetPoint, Vector3.up);
            }
        }
        catch
        {
            SetLockOn(false);
        }

    }

    private void ResetCamera()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        currentCoroutine = StartCoroutine(ResetCameraSequence());
    }

    private IEnumerator ResetCameraSequence()
    {
        if (PlayerController.Instance == null)
        {
            yield break;
        }

        Quaternion start = transform.rotation;
        Quaternion end = PlayerController.Instance.transform.rotation;
        float timer = 0f;

        while (timer < lockOnDuration)
        {
            timer += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(start, end, timer / lockOnDuration);
            yield return null;
        }

        transform.rotation = end;
        currentCoroutine = null;
    }

    //----------------------------------------------------------

    private void SetLockOn(bool lockOn)
    {
        lockOnToggled = lockOn;
        isLockedOn = lockOn;
        if (lockOn)
        {
            PlayerController.Instance.lockOnUI.LockToTarget(lockOnTarget);
            if (currentCoroutine != null)
            {
                StopCoroutine(currentCoroutine);
            }
            currentCoroutine = StartCoroutine(LockOnToTargetSequence());
        }
        else
        {
            PlayerController.Instance.lockOnUI.Unlock();
        }
    }


    private IEnumerator LockOnToTargetSequence()
    {
        if (PlayerController.Instance == null)
        {
            yield break;
        }

        Quaternion targetRotation = Quaternion.LookRotation(targetPoint, Vector3.up);
        float timer = 0;

        Quaternion start = transform.rotation;
        Quaternion end = targetRotation;

        while (timer < lockOnDuration)
        {
            timer += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(start, targetRotation, timer / lockOnDuration);
            yield return null;
        }

        transform.rotation = end;
        currentCoroutine = null;
    }
}
