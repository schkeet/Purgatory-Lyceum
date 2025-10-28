using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent agent = null;

#region timers
    private float t;
    private float t2;
    private float t3;
    private float t4;
    private float t5;
    private float t6;
    private float t7;
#endregion

    private Transform target;
    public Animator anim;
    public Animator eventanim;
    public Animator hitfx;
    public Rigidbody rb;
    public GameObject spawnParticle;
    public bool grounded;
    public LayerMask whatIsGround;
    private Vector3 normalVector = Vector3.up;
    private Vector3 wallNormalVector;
    private Vector3 direction;
    private float threshold = 0.01f;
    public Transform orientation;
    public float counterMovement = 0.175f;
    bool AllowRotate = true;
    bool weLungin = false;
    float cdtimer = 3f;
    bool cd = false;
    public float speed;
    public float maxspeed;
    private bool jumping = false;
    private bool spawned = false;
    private bool canLunge = true;
    public bool dying = false;
    private float ogas;
    private bool airborne = false;
    public bool knocked = false;
    public float knockBackPower = 1;
    private float ogdrag;
    public enum EnemyTypes
    {
        Walker,
        Flying,
        Crawler,
        Static
    };

    public bool Leaper = false;


    public EnemyTypes EnemyType;



    private void Start()
    {
        GetReferences();
        if (EnemyType == EnemyTypes.Walker)
        {
            agent.enabled = false;
            ogas = agent.speed;
            anim.Play("Spawn");
        }
        ogdrag = rb.drag;
        Instantiate(spawnParticle, transform.position, transform.rotation);
    }

    private void Update()
    {
        
        //AI for Walkers
        if (!dying && EnemyType == EnemyTypes.Walker)
        {
            // Spawn Animation //
            if (!spawned)
            {
                t3 = t3 + Time.deltaTime;
            }

            if (!spawned && t3 >= 4)
            {
                agent.enabled = true;
                spawned = true;
            }

            // Falling Anim //
            if (!grounded && !anim.isInitialized)
            {
                anim.Play("Jumping");
            }


            // Lunge Cooldown //
            cdtimer = cdtimer + Time.deltaTime;
            if (cdtimer >= UnityEngine.Random.Range(5, 7)) { cd = false; }
            // Knockback //
            //if (knocked)
            //{
            //    Knockback();
            //}


            // Landing //
            if (transform.position.y > 1.2)
            {
                airborne = true;
            }
            if (grounded && airborne && transform.position.y < 1.2)
            {
                airborne = false;
                anim.Play("Land");
                rb.isKinematic = true;
                jumping = false;
                eventanim.Play("EventLand");
            }



            // Enemy Type - Walker//
            if (EnemyType == EnemyTypes.Walker)
            {
                rb.AddForce(Vector3.down * Time.deltaTime * 10);

                if (target != null)
                {
                    MoveToTarget();

                    //Leaper
                    if (Leaper == true && weLungin == false)
                    {
                        Vector3 direction = target.position - transform.position;

                        float DistanceToTarget = Vector3.Distance(transform.position, target.position);

                        if (DistanceToTarget <= agent.stoppingDistance && !cd)
                        {
                            anim.Play("Idle");
                            weLungin = true;
                        }
                        else if (DistanceToTarget > agent.stoppingDistance)
                        {
                            weLungin = false;
                        }
                    }
                }
            }

            // Lunge Mechanic //
            if (weLungin && canLunge && !cd)
            {
                Lunge();
            }
        }


        //AI for Flying
        if(!dying && !knocked && EnemyType == EnemyTypes.Flying)
        {
            // Spawn Animation //
            if (!spawned)
            {
                t3 = t3 + Time.deltaTime;
            }

            if (!spawned && t3 >= 4)
            {
                spawned = true;
            }
            RotateToTarget();
            FlyForward();
        }

        //AI for Crawlers
        if (!dying && EnemyType == EnemyTypes.Crawler)
        {
            MoveToTarget();
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            target = transform;
        }
        direction = target.position + new Vector3(0, (float)1.5, 0) - transform.position;
    }

    private void RotateToTarget()
    {
        if (EnemyType == EnemyTypes.Walker && AllowRotate == true)
        {
            Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = new Quaternion(0, rotation.y, 0, rotation.w);
        }

        if (EnemyType == EnemyTypes.Flying && AllowRotate == true)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            Quaternion current = rb.rotation;

            float DistanceToTarget = Vector3.Distance(transform.position, target.position);

            rb.rotation = Quaternion.Slerp(current, rotation, Time.deltaTime * DistanceToTarget>5 ? 4 : 20);
        }

    }

    private void MoveToTarget()
    {
        if(EnemyType == EnemyTypes.Walker)
        {
            agent.SetDestination(target.position);
        }
        if (EnemyType == EnemyTypes.Crawler) 
        {
            t6 += Time.deltaTime;
            t7 += Time.deltaTime;
            anim.SetBool("Moving", true);
            anim.speed = Mathf.Clamp(agent.velocity.magnitude, 0, 2f);
            if (t6 > 0.4 && target != transform)
            {
                agent.SetDestination(new Vector3(transform.position.x + UnityEngine.Random.Range(-2, 2), transform.position.y, transform.position.z + UnityEngine.Random.Range(-2, 2)));
                t6 = 0;
            }
            else if (t7 > UnityEngine.Random.Range(0.3f, 0.6f) && target != transform)
            {
                agent.SetDestination(target.position);
                t7 = 0;
            }
            else if (t7 > UnityEngine.Random.Range(0.3f, 0.6f) && target == transform)
            {
                agent.enabled = false;
                anim.speed = 1;
                anim.SetBool("Taunt", true);
            }

        }
        if (EnemyType == EnemyTypes.Walker && agent.isOnNavMesh && agent.enabled)
        {

            if (cd)
            {
                agent.stoppingDistance = 0f;
            }
            if (!cd)
            {
                agent.stoppingDistance = UnityEngine.Random.Range(6, 10);
            }
            agent.SetDestination(target.position);
            RotateToTarget();
            anim.SetBool("Moving", true);

            if (target == transform)
            {
                anim.SetBool("Moving", false);
            }
        }
        if (EnemyType == EnemyTypes.Crawler && agent.isOnNavMesh && agent.enabled)
        {
            agent.stoppingDistance = 0f;
        }
    }

    #region Walker funcs



    private void CounterMovement(float x, float y, Vector2 mag)
    {

        //Counter movement
        if (Math.Abs(mag.x) > threshold && Math.Abs(x) < 0.05f || (mag.x < -threshold && x > 0) || (mag.x > threshold && x < 0))
        {
            rb.AddForce(10 * orientation.transform.right * Time.deltaTime * -mag.x * counterMovement);
        }
        if (Math.Abs(mag.y) > threshold && Math.Abs(y) < 0.05f || (mag.y < -threshold && y > 0) || (mag.y > threshold && y < 0))
        {
            rb.AddForce(10 * orientation.transform.forward * Time.deltaTime * -mag.y * counterMovement);
        }
    }

    private void Lunge()
    {
        eventanim.Play("EventLunge");
    }

    public void ChargeLunge()
    {
        Vector3 direction = target.position - transform.position;
        float DistanceToTarget = Vector3.Distance(transform.position, target.position);
        float modifier = Mathf.Clamp(DistanceToTarget, 9, 12);
        Quaternion current = transform.localRotation;
        if (!jumping)
        {
            AllowRotate = true;
            anim.Play("ChargeLunge");
            agent.speed = 0;
            Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(current , new Quaternion(0, rotation.y, 0, rotation.w), Time.deltaTime * (float)0.1);
            rb.isKinematic = false;
            jumping = true;
            cdtimer = 0f;
        }
    }
    public void LungeTarget()
    {
            Vector3 direction = target.position - transform.position;
            float DistanceToTarget = Vector3.Distance(transform.position, target.position);
            float modifier = Mathf.Clamp(DistanceToTarget, 9, 12);

            RaycastHit hit;
            Physics.Raycast(transform.position + new Vector3(0, (float)0.5, 0), transform.forward, out hit, 10);


            if (target != transform && hit.collider.CompareTag("Player"))
            {
                agent.enabled = false;
                anim.Play("Jump");
                AllowRotate = false;
                //rb.transform.up += new Vector3(0, (float)0.5, 0);
                rb.AddForce(Vector3.up * 20, ForceMode.Impulse);
                rb.AddForce(rb.transform.forward * 30, ForceMode.Impulse);
                jumping = false;
                weLungin = false;
                cdtimer = 0f;
                cd = true;
            }
    }

   public void Land()
   {
        jumping = false;
        airborne = false;
        weLungin = false;
        agent.enabled = true;
        rb.isKinematic = true;
        AllowRotate = true;
        agent.SetDestination(target.position);
        agent.speed = ogas;
        cdtimer = 0f;
        cd = true;
        eventanim.Play("EventIdle");
    }

    public void Knockback()
    {
        spawned = true;
        t3 = 5;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        anim.Play("Jump");
            rb.AddForce(direction * -2 + Vector3.up, ForceMode.Impulse);
            rb.AddForce(Vector3.up * 10, ForceMode.Impulse);
            weLungin = false;

    }
    #endregion


    #region Flying funcs
    private void FlyForward()
    {
        if (rb.velocity.normalized.x < maxspeed && rb.velocity.normalized.y < maxspeed && rb.velocity.normalized.z < maxspeed)
        {
            rb.AddForce(rb.transform.forward * speed);
            rb.AddForce(rb.transform.up * Mathf.Sin(0.2f));
        }
        if (grounded)
        {
            rb.AddForce(Vector3.up * UnityEngine.Random.Range(0.01f, 0.1f), ForceMode.Impulse);
        }
    }

    public void FlyKnockback()
    {
        spawned = true;
        t3 = 5;
        rb.velocity = Vector3.zero;
        rb.AddForce(direction * (float)-1 * knockBackPower, ForceMode.Impulse);
        rb.AddForce(Vector3.up * (float)2 * knockBackPower, ForceMode.Impulse);
        rb.useGravity = true;
        rb.drag = 0;
        knocked = true;
    }

    public void UnKnock()
    {
        knocked = false;
        rb.useGravity = false;
        rb.drag = ogdrag;
    }

    #endregion

    #region boring stuff
    private void GetReferences()
    {
        if (EnemyType == EnemyTypes.Walker || EnemyType == EnemyTypes.Crawler)
        {
            agent = GetComponent<NavMeshAgent>();
        }
        target = FindObjectOfType<PlayerHp>().gameObject.transform;
        rb = GetComponent<Rigidbody>();
    }
    private bool IsFloor(Vector3 v)
    {
        float angle = Vector3.Angle(Vector3.up, v);
        return angle < 45;
    }

    private bool cancellingGrounded;

    /// <summary>
    /// Handle ground detection
    /// </summary>
    private void OnCollisionStay(Collision other)
    {
        //Make sure we are only checking for walkable layers
        int layer = other.gameObject.layer;
        if (whatIsGround != (whatIsGround | (1 << layer))) return;

        //Iterate through every collision in a physics update
        for (int i = 0; i < other.contactCount; i++)
        {
            Vector3 normal = other.contacts[i].normal;
            //FLOOR
            if (IsFloor(normal))
            {
                grounded = true;
                cancellingGrounded = false;
                normalVector = normal;
                CancelInvoke(nameof(StopGrounded));
            }
        }

        //Invoke ground/wall cancel, since we can't check normals with CollisionExit
        float delay = 3f;
        if (!cancellingGrounded)
        {
            cancellingGrounded = true;
            Invoke(nameof(StopGrounded), Time.deltaTime * delay);
        }
    }

    private void StopGrounded()
    {
        grounded = false;
    }

    public void StopLunging()
    {
        weLungin = false;
        agent.speed = ogas;
        jumping = false;
        if (!airborne)
        {
            Land();
        }
    }

    public void EnablePhysics()
    {
        agent.enabled = false;
        rb.isKinematic = false;
        AllowRotate = false;
    }

    public void DisablePhysics()
    {
        agent.enabled = true;
        rb.isKinematic = true;
        AllowRotate = true;
        agent.SetDestination(target.position);
        agent.speed = ogas;
    }
    #endregion
}