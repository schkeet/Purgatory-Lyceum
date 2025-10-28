using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHp : MonoBehaviour
{
    [Range(1,500)] public float maxHP;
    float hp;
    public GameObject deathParticle;
    public float deathDelay;
    public bool dying = false;
    public Rigidbody rb;
    public NavMeshAgent agent = null;
    public GameObject hitbox;
    public Animator anim;
    private float invcd;
    private float t;


    void Start()
    {
        hp = maxHP;
    }


    public void Damage(float amount)
    {
        if (invcd > 0.5)
        {
            hp -= amount;
            invcd = 0;
        }
    }

    private void Update()
    {
        GetComponent<Enemy>().dying = dying;
        invcd = invcd + Time.deltaTime;
        if (hp < 1)
        {
            dying = true;
            Destroy(hitbox);
            t += Time.deltaTime;
            if (GetComponent<Enemy>().EnemyType == Enemy.EnemyTypes.Flying)
            {
                rb.useGravity = true;
            }
            if (GetComponent<Enemy>().EnemyType != Enemy.EnemyTypes.Flying)
            {
                rb.constraints = RigidbodyConstraints.FreezePosition;
            }
            if (agent != null)
            {
                agent.isStopped = true;
            }
            if (anim != null)
            {
                anim.Play("Death");
            }


            if (t > deathDelay)
            {

                Instantiate(deathParticle, transform.position, transform.rotation);
                Destroy(gameObject);
                
            }
        }
    }
}
