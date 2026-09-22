using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    public static PlayerInputController Instance { get; private set; }
    public Vector3 moveInputVector { get; private set; }
    public Vector2 lookInputVector { get; private set; }
    public bool lockOn { get; private set; }

    private void Awake()
    {
        if(Instance!=null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnMove(InputValue inputValue)
    {
        Vector2 rawVector = inputValue.Get<Vector2>();
        moveInputVector = new Vector3(rawVector.x, 0, rawVector.y);
    }

    private void OnLook(InputValue inputValue)
    {
        lookInputVector = inputValue.Get<Vector2>();
    }

    private void OnLockOn(InputValue inputValue)
    {
        lockOn = inputValue.isPressed;
    }

    private void LateUpdate()
    {
        lockOn = false;
    }
}