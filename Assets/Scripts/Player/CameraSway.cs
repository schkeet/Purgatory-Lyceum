using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSway : MonoBehaviour
{
    public Camera cam;
    public Rigidbody playerrb;
    public Transform player;
    private float playerspeed;
    private float ogfov;
    
    // Update is called once per frame
    private void Start()
    {
        ogfov = cam.fieldOfView;
    }
    void LateUpdate()
    {
        if (playerrb != null)
        {
            playerspeed = (playerrb.velocity.x + playerrb.velocity.z);
            if (playerspeed < 0)
            {
                playerspeed = playerspeed * -1;
            }

            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, cam.fieldOfView + playerspeed * (float)0.7, 2 * Time.deltaTime);
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, ogfov, 2 * Time.deltaTime);
        }
    }
}
