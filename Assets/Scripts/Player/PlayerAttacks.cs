using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttacks : MonoBehaviour
{
    public float dmg = 25;
    public float attackspeed = 1F;
    private float cd = 0.5F;
    private float cdtimer = 0.0F;
    public Animator hitboxanim = null;
    public Animator swordanim = null;
    private bool attack2 = false;
    public bool canAttack = true;
    private float idleanimcd = 7f;
    private float idleanimtime = 8.5f;

    // Update is called once per frame
    void Update()
    {
        basicAttack();
    }

    private void basicAttack()

    {
        idleanimtime = idleanimtime + Time.deltaTime;
        cdtimer = cdtimer + Time.deltaTime;
        if (Input.GetButton("Fire1") && cdtimer > cd && cdtimer < cd + 0.1f && canAttack && idleanimtime < idleanimcd)
        {
            cd = cdtimer + attackspeed;
            
            if (attack2 == true)
            {
                hitboxanim.Play("Attack2");
                swordanim.Play("Attack2");
                attack2 = false;
            }
            else
            {
                hitboxanim.Play("Attack1");
                swordanim.Play("Attack1");
                attack2 = true;
            }
            

            cd = cd - cdtimer;
            cdtimer = 0.0F;
            idleanimtime = 0f;
        }

        if (Input.GetButton("Fire1") && cdtimer > cd + 0.1f && canAttack && idleanimtime < idleanimcd)
        {

            cd = cdtimer + attackspeed;

            hitboxanim.Play("Attack1");
            swordanim.Play("Attack1");
            attack2 = true;

            cd = cd - cdtimer;
            cdtimer = 0.0F;
            idleanimtime = 0f;


        }

        if (Input.GetButton("Fire1") && cdtimer > cd + 0.1f && canAttack && idleanimtime >= idleanimcd )
        {
            
            cd = cdtimer + attackspeed;

            hitboxanim.Play("Attack1");
            swordanim.Play("Attack0");
            attack2 = true;

            cd = cd - cdtimer;
            cdtimer = 0.0F;
            idleanimtime = 0f;


        }
    }



}
