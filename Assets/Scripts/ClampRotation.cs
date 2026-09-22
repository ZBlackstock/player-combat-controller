using UnityEngine;

public class ClampRotation : MonoBehaviour
{
    [SerializeField] private bool clampX;
    [SerializeField] private Vector2 xMinMax;
    [SerializeField] private bool clampY;
    [SerializeField] private Vector2 yMinMax;
    [SerializeField] private bool clampZ;
    [SerializeField] private Vector2 zMinMax;

    float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        return angle;
    }

    void LateUpdate()
    {
        Vector3 eulerRotation = transform.rotation.eulerAngles;

        float x = NormalizeAngle(eulerRotation.x);
        float y = NormalizeAngle(eulerRotation.y);
        float z = NormalizeAngle(eulerRotation.z);

        transform.rotation = Quaternion.Euler(
            clampX ? Mathf.Clamp(x, xMinMax.x, xMinMax.y) : x,
            clampY ? Mathf.Clamp(y, yMinMax.x, yMinMax.y) : y,
            clampZ ? Mathf.Clamp(z, zMinMax.x, zMinMax.y) : z
        );
    }
}
