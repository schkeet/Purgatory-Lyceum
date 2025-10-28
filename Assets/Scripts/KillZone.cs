using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerHp>().Damage(9999);
        }
        if (other.CompareTag("Enemy"))
        {
            other.gameObject.GetComponent<EnemyHp>().Damage(9999);
        }
    }
}
