using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    public GameObject hitp;
    public PlayerAttacks pa;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.gameObject.GetComponent<EnemyHp>().Damage(pa.dmg);
            Instantiate(hitp, new Vector3(other.transform.position.x, other.transform.position.y, other.transform.position.z), other.transform.rotation);
            other.gameObject.GetComponent<Enemy>().eventanim.Play("EventKnockback");
            other.gameObject.GetComponent<Enemy>().hitfx.Play("HitEffect");
        }
    }
}

