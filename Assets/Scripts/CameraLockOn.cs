using UnityEngine;

public class CameraLockOn : MonoBehaviour
{
    void Update()
    {
        if (PlayerInputController.Instance.lockOn)
        {
            //change to slerp
            transform.rotation = PlayerController.Instance.transform.rotation;
        }
    }
}
