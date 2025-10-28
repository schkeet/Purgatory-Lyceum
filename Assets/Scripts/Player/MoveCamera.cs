using UnityEngine;

public class MoveCamera : MonoBehaviour
{

    public Transform player;

    void Update()
    {
        if (player != null)
        {
          transform.position = Vector3.Lerp(transform.position, player.transform.position, Time.deltaTime*100);
        }
    }
}