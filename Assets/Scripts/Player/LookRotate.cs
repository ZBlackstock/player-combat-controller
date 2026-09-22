using UnityEngine;

public class LookRotate : MonoBehaviour
{
    [SerializeField] private float rotateSpeed;

    void Update()
    {
        if (PlayerInputController.Instance.lookInputVector == Vector2.zero)
        {
            return;
        }
        HandleRotation();
    }

    private void HandleRotation()
    {
        Vector3 vectorRotation = new Vector3(-PlayerInputController.Instance.lookInputVector.y * rotateSpeed, PlayerInputController.Instance.lookInputVector.x * rotateSpeed, 0);
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + vectorRotation * Time.deltaTime);
    }
}
