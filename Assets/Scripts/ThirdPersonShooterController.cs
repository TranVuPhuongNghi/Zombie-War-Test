using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonShooterController : MonoBehaviour
{
    [Header("Aiming Settings")]
    [SerializeField] private LayerMask aimAtColliderMask;
    [SerializeField] private Transform debugTransform;
    [SerializeField] private float rotateToAimDirectionSpeed = 20f;
    [SerializeField] private float maxAimDistance = 100f;

    [Header("Dependencies")]
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private PlayerController playerController;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;

        if (playerShooting == null) playerShooting = GetComponent<PlayerShooting>();
        if (playerController == null) playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (playerShooting == null || playerController == null) return;

        Vector3 worldAimTarget = GetMouseToScreenPoint();

        if (playerShooting.IsAiming)
        {
            playerController.SetRotateWhenMoveByInput(false);

            Vector3 aimDirection = (worldAimTarget - transform.position);
            aimDirection.y = 0; 

            if (aimDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(aimDirection.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateToAimDirectionSpeed * Time.deltaTime);
            }
        }
        else
        {
            playerController.SetRotateWhenMoveByInput(true);
        }
    }

    public Vector3 GetMouseToScreenPoint()
    {
        if (mainCamera == null) mainCamera = Camera.main;

        Vector2 centerScreenPoint = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        Ray ray = mainCamera.ScreenPointToRay(centerScreenPoint);

        Vector3 mouseWorldPosition;

        if (Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimAtColliderMask))
        {
            mouseWorldPosition = hit.point;
        }
        else
        {
            mouseWorldPosition = ray.GetPoint(maxAimDistance);
        }

        if (debugTransform != null)
        {
            debugTransform.position = mouseWorldPosition;
        }

        return mouseWorldPosition;
    }
}
