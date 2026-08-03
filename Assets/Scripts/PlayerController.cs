using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;
    [SerializeField] private float aimSpeed;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    [SerializeField] private Joystick joystick;
    [SerializeField] private float joystickRunThreshold;

    [SerializeField] private CharacterController characterController;
    [SerializeField] private PlayerAnimation playerAnimation;
    [SerializeField] private PlayerShooting playerShooting;

    private Vector3 currentVelocity;
    private bool rotateWhenMoveByInput = true;

    // Start is called before the first frame update
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleAnimation();
    }

    private void HandleMovement()
    {
        float pcX = Input.GetAxisRaw("Horizontal");
        float pcZ = Input.GetAxisRaw("Vertical");

        Vector2 pcInput = new Vector2(pcX, pcZ);

        Vector2 mobileInput = joystick != null ? new Vector2(joystick.Horizontal, joystick.Vertical) : pcInput;
        
        bool isUsingPC = pcInput.sqrMagnitude > 0;
        Vector2 currentInput = isUsingPC ? pcInput : mobileInput;

        float inputMagnitude = currentInput.magnitude;
        if (inputMagnitude < 0.05f)
        {
            currentInput = Vector2.zero;
            inputMagnitude = 0f;             
        }

        float targetSpeed = 0f;
        if (inputMagnitude > 0)
        {
            if(playerShooting != null && playerShooting.IsAiming)
            {
                targetSpeed = aimSpeed;
            }
            else if (isUsingPC)
            {
                bool isShiftPressed = Input.GetKey(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
                targetSpeed = isShiftPressed ? runSpeed : walkSpeed;
            }
            else
            {
                targetSpeed = (inputMagnitude >= joystickRunThreshold) ? runSpeed : walkSpeed;
            }
        }
        

        Vector3 camRight = Camera.main.transform.right;
        Vector3 camForward = Camera.main.transform.forward;

        camRight.y = 0;
        camForward.y = 0;

        camRight.Normalize();
        camForward.Normalize();

        Vector3 direction = (camRight * currentInput.x + camForward * currentInput.y).normalized;
        Vector3 targetVelocity = targetSpeed * direction;

        float accelRate = direction.sqrMagnitude > 0 ? acceleration : deceleration;

        currentVelocity = Vector3.Lerp(
            currentVelocity,
            targetVelocity,
            accelRate * Time.deltaTime
            );

        if (playerAnimation != null && playerAnimation.IsBaseHurting)
        {
            return;
        }

        characterController.Move(currentVelocity * Time.deltaTime);

        if (rotateWhenMoveByInput)
        {
            HandleLookRotation(direction);
        }
    }

    private void HandleLookRotation(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
                );
        }
    }

    private void HandleAnimation()
    {
        float maxSpeed = runSpeed > 0 ? runSpeed : walkSpeed;

        float speedPercent = currentVelocity.magnitude/runSpeed;

        playerAnimation.SetMoveSpeed(speedPercent);
    }

    public void SetRotateWhenMoveByInput(bool newRotate)
    {
        rotateWhenMoveByInput = newRotate;
    }
}
