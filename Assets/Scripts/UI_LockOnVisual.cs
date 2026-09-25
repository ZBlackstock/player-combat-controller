using UnityEngine;

public class UI_LockOnVisual : MonoBehaviour
{
    [SerializeField] private RectTransform lockOnVisualTransform; 
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Canvas canvas;          
    public Transform currentTarget;
    Vector3 screenPos = Vector3.zero;

    public void LockToTarget(Transform target)
    {
        currentTarget = target;
    }

    public void Unlock()
    {
        currentTarget = null;
    }

    void LateUpdate()
    {
        if (currentTarget == null)
        {
            if (lockOnVisualTransform.gameObject.activeSelf)
            {
                lockOnVisualTransform.gameObject.SetActive(false);
            }
            return;
        }

        screenPos = mainCamera.WorldToScreenPoint(currentTarget.position);

        if (IsBehindCamera())
        {
            lockOnVisualTransform.gameObject.SetActive(false);
        }
        else
        {
            if (!lockOnVisualTransform.gameObject.activeSelf)
            {
                lockOnVisualTransform.gameObject.SetActive(true);
            }

            lockOnVisualTransform.position = screenPos;
        }
    }
    // method to assign target;
    private bool IsBehindCamera()
    {
        return screenPos.z < 0; 
    }
}
