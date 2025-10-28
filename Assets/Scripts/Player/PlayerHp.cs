using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerHp : MonoBehaviour
{
    [Range(1, 500)] public float maxHP;
    float hp;
    public GameObject deathParticle;
    private float deathDelay;
    public bool dying = false;
    public Rigidbody rb;
    public PlayerAttacks pa;
    public Volume vol;
    private ColorAdjustments ca;
    private ColorCurves cc;
    public PlayerMovement pm;

    void Start()
    {
        hp = maxHP;
        vol.profile.TryGet<ColorAdjustments>(out ca);
        vol.profile.TryGet<ColorCurves>(out cc);
    }


    public void Damage(float amount)
    {
        hp -= amount;
    }

    private void Update()
    {
        if (hp < 1)
        {
            ca.saturation.overrideState = true;
            ca.saturation.value = Mathf.Lerp(ca.saturation.value, -75, 1 * Time.deltaTime);
            dying = true;
            deathDelay = deathDelay + Time.deltaTime;
            GetComponent<PlayerMovement>().enabled = false;
            pa.canAttack = false;

            if (deathDelay > 2f)
            {
                cc.active = true;
                ca.saturation.value = 100;
                Instantiate(deathParticle, transform.position, transform.rotation);
                Destroy(gameObject);
            }
        }
    }
}
