using Cinemachine;
using UnityEngine;

public class ThirdPersonCameraController : MonoBehaviour
{
    [Header("Camera References")]
    [SerializeField] private CinemachineVirtualCamera normalCamera;
    [SerializeField] private CinemachineVirtualCamera aimCamera;
    [SerializeField] private Transform cameraFollowTarget; 

    [Header("Dependencies")]
    [SerializeField] private PlayerShooting playerShooting;

    [Header("Sensitivity Settings")]
    [SerializeField] private float defaultSensitivity = 1.5f;
    [SerializeField] private float aimSensitivity = 0.8f;
    [SerializeField] private bool invertY = false;

    [Header("Pitch Limits")]
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 70f;

    [Header("Priority Settings")]
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        if (playerShooting == null)
        {
            playerShooting = GetComponent<PlayerShooting>();
        }
    }

    private void Start()
    {
        if (cameraFollowTarget != null)
        {
            Vector3 currentEuler = cameraFollowTarget.eulerAngles;
            yaw = currentEuler.y;
            pitch = currentEuler.x;
        }
    }

    private void Update()
    {
        HandleMouseInput();
    }

    private void LateUpdate()
    {
        UpdateCameraRotation();
        UpdateCameraPriority();
    }


    private void HandleMouseInput()
    {
        if (playerShooting == null) return;

        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");

        float currentSensitivity = playerShooting.IsAiming ? aimSensitivity : defaultSensitivity;

        yaw += mouseX * currentSensitivity;
        yaw = ClampAngle(yaw, float.MinValue, float.MaxValue);

        pitch += (invertY ? mouseY : -mouseY) * currentSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void UpdateCameraRotation()
    {
        if (cameraFollowTarget == null) return;

        cameraFollowTarget.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void UpdateCameraPriority()
    {
        if (playerShooting == null || normalCamera == null || aimCamera == null) return;

        bool isAiming = Input.GetMouseButton(1); 

        normalCamera.Priority = isAiming ? inactivePriority : activePriority;
        aimCamera.Priority = isAiming ? activePriority : inactivePriority;
    }

    private float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360f) angle += 360f;
        if (angle > 360f) angle -= 360f;
        return Mathf.Clamp(angle, min, max);
    }
}
