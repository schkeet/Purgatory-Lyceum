using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordSway : MonoBehaviour
{
    private Vector3 direction;
    public Rigidbody playerrb;

    void LateUpdate()
    {
        if (playerrb != null)
        {
            direction = playerrb.velocity * (float)-0.001;
            direction.y = playerrb.velocity.y * (float)-0.001;
            Mathf.Clamp(direction.x, (float)-0.01, (float)0.01);
            Mathf.Clamp(direction.y, (float)-0.01, (float)0.01);
            Mathf.Clamp(direction.z, (float)-0.01, (float)0.01);
            transform.position = transform.position + direction;
        }
    }
}
