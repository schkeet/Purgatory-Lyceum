using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionIgnore : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Physics.IgnoreLayerCollision(0, 0);
        Physics.IgnoreLayerCollision(0, 6);
        Physics.IgnoreLayerCollision(0, 7);
    }
}
