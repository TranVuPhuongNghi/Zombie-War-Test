using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonShooterController : MonoBehaviour
{
    [SerializeField] private LayerMask aimAtColliderMask;
    [SerializeField] private Transform debugTransform;
    [SerializeField] private float rotateToAimDirectionSpeed;
    [SerializeField] private float maxAimDistance = 100f;

    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private PlayerController playerController;

    // Update is called once per frame
    void Update()
    {
        Vector3 worldAimTarget = GetMouseToScreenPoint();
        worldAimTarget.y = transform.position.y;

        if (playerShooting.IsAiming)
        {
            playerController.SetRotateWhenMoveByInput(false);
            
            Vector3 aimDirection = (worldAimTarget - transform.position).normalized;
            aimDirection.y = 0;

            if (aimDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(aimDirection);

                transform.rotation = Quaternion.Slerp
                (transform.rotation, targetRotation, rotateToAimDirectionSpeed * Time.deltaTime);
            }
        }
        else
        {
            playerController.SetRotateWhenMoveByInput(true);
        }
    }

    public Vector3 GetMouseToScreenPoint()
    {
        Vector3 mouseWorldPosition;

        Vector2 centerScreenPoint = new Vector2(Screen.width / 2f, Screen.height / 2f);

        Ray ray = Camera.main.ScreenPointToRay(centerScreenPoint);

        if (Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimAtColliderMask))
        {
            debugTransform.position = hit.point;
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
