using Cinemachine;
using UnityEngine;

public class ThirdPersonShooterController : MonoBehaviour
{
    [SerializeField] private CinemachineFreeLook normalCamera;
    [SerializeField] private CinemachineFreeLook aimCamera;

    [SerializeField] private PlayerShooting playerShooting;

    [SerializeField] private float defaultSensitivity = 2.5f;

    [SerializeField] private float aimSensitivity = 1.0f;

    [SerializeField] private bool invertY = false;

    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 70f;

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

        ValidateReferences();

        InitializeCameraRotation();
        DisableCinemachineInput();
    }

    private void Update()
    {
        if (playerShooting == null) return;

        UpdateMouseRotation();
        UpdateCameraRotation();
    }

    private void LateUpdate()
    {
        if (playerShooting == null) return;

        UpdateCameraPriority();
    }

    private void ValidateReferences()
    {
        if (normalCamera == null)
        {
            Debug.LogError("[ThirdPersonShooterController] Thiếu Normal FreeLook Camera!", this);
        }

        if (aimCamera == null)
        {
            Debug.LogError("[ThirdPersonShooterController] Thiếu Aim FreeLook Camera!", this);
        }

        if (playerShooting == null)
        {
            Debug.LogError("[ThirdPersonShooterController] Thiếu PlayerShooting Component!", this);
        }
    }

    private void InitializeCameraRotation()
    {
        if (normalCamera == null) return;

        yaw = normalCamera.m_XAxis.Value;
        float normalizedPitch = normalCamera.m_YAxis.Value;

        pitch = Mathf.Lerp(minPitch, maxPitch, normalizedPitch);
    }

    private void UpdateMouseRotation()
    {
        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");

        float currentSensitivity = playerShooting.IsAiming ? aimSensitivity : defaultSensitivity;

        yaw += mouseX * currentSensitivity;

        if (invertY)
        {
            mouseY = -mouseY;
        }

        pitch -= mouseY * currentSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void UpdateCameraRotation()
    {
        if (normalCamera == null || aimCamera == null) return;

        float normalizedPitch = Mathf.InverseLerp(minPitch, maxPitch, pitch);

        normalCamera.m_XAxis.Value = yaw;
        normalCamera.m_YAxis.Value = normalizedPitch;

        aimCamera.m_XAxis.Value = yaw;
        aimCamera.m_YAxis.Value = normalizedPitch;
    }

    private void UpdateCameraPriority()
    {
        bool isAiming = playerShooting.IsAiming;

        normalCamera.Priority = isAiming ? inactivePriority : activePriority;
        aimCamera.Priority = isAiming ? activePriority : inactivePriority;
    }

    private void DisableCinemachineInput()
    {
        if (normalCamera != null)
        {
            normalCamera.m_XAxis.m_InputAxisName = string.Empty;
            normalCamera.m_YAxis.m_InputAxisName = string.Empty;
        }

        if (aimCamera != null)
        {
            aimCamera.m_XAxis.m_InputAxisName = string.Empty;
            aimCamera.m_YAxis.m_InputAxisName = string.Empty;
        }
    }
}
