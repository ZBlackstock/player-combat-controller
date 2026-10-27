using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    public static PlayerInputController Instance { get; private set; }
    public Vector3 moveInputVector { get; private set; }
    public float leftStickAngle { get; private set; }
    public Vector2 lookInputVector { get; private set; }
    public bool lockOn { get; private set; }
    public bool run { get; private set; }
    public bool attackRight { get; private set; }
    public bool attackLeft { get; private set; }
    public bool attackUp { get; private set; }
    public bool attackDown { get; private set; }
    public bool roll { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Update()
    {
        if (moveInputVector.sqrMagnitude > 0.01f)
        {
            leftStickAngle = Mathf.Atan2(moveInputVector.x, moveInputVector.z) * Mathf.Rad2Deg;
        }
        else
        {
            leftStickAngle = 0f;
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

    private void OnRun(InputValue inputValue)
    {
        run = inputValue.isPressed;
    }

    private void OnAttackRight(InputValue inputValue)
    {
        attackRight = inputValue.isPressed;
    }

    private void OnAttackLeft(InputValue inputValue)
    {
        attackLeft = inputValue.isPressed;
    }

    private void OnAttackUp(InputValue inputValue)
    {
        attackUp = inputValue.isPressed;
    }

    private void OnAttackDown(InputValue inputValue)
    {
        attackDown = inputValue.isPressed;
    }

    private void OnRoll(InputValue inputValue)
    {
        roll = inputValue.isPressed;
    }

    private void LateUpdate()
    {
        lockOn = false;
        run = false;
        attackRight = false;
        attackLeft = false;
        attackUp = false;
        attackDown = false;
        roll = false;
    }
}