using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectAutoReturnToPool : MonoBehaviour
{
    [SerializeField] private float autoReturnToPoolTime = 3f;

    private void OnEnable()
    {
        Invoke(nameof(ReturnToPool), autoReturnToPoolTime);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(ReturnToPool));
    }

    private void ReturnToPool()
    {
        ObjectPoolManager.Instance.PutBackToPool(gameObject);
    }
}
