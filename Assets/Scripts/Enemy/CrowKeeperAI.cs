using System;
using System.Collections;
using Pathfinding;
using UnityEngine;

public class CrowKeeperAI : MonoBehaviour
{
    public GameObject target;
    [SerializeField] private float speed = 2600f;
    bool isFacingRight = true;

    float detectRange = 17f;
    float teleRange = 12f;
    float shootRange = 8f;
    float teleBackwardRange = 4f;

    public bool canTeleport;
    public bool canShoot;
    public bool isTeleporting;
    public bool isShooting;
    
    public GameObject magicBulletPrefabs;
    public Transform shootPosition;

    private float nextWaypointDistance = 2;
    int currentWaypoint = 0;
    private bool reachedEndOfPath;

    Path path;
    Seeker seeker;
    Rigidbody2D rb;
    Animator animator;

    public enum States
    {
        Idle,
        Walk,
        Shoot,
        Teleport,
    };

    public States currentState;
    public States previousState;

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        InvokeRepeating("UpdatePath", 0, 0.5f);
    }

    private void Awake()
    {
        canShoot = true;
    }

    void Update()
    {
        HandleFlip();
        if(currentState != previousState)
        {
            HandleStatesTransition(currentState, previousState);
            previousState = currentState;
        }

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));

        float distance = Vector2.Distance(target.transform.position, transform.position);

        if (distance > detectRange)
        {
            currentState = States.Idle;
        }
        else if (distance <= detectRange && distance > teleRange)
        {
            currentState = States.Walk;
        }
        else if(distance <= teleRange && distance > shootRange && canTeleport)
        {
            currentState = States.Teleport;
        }
        else if(distance <= shootRange && distance > teleBackwardRange && canShoot)
        {
            currentState = States.Shoot;
        }
        else if(distance <= teleBackwardRange && canTeleport)
        {
            currentState = States.Teleport;
        }
    }

    private void FixedUpdate()
    {
        if(path == null)
        {
            return;
        }

        if(currentWaypoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
            return;
        }
        else
        {
            reachedEndOfPath = false;
        }

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);
        if(distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }

        if (isTeleporting || isShooting) return;//Bug đang Shoot thì Teleport hoặc ngược lại đang Teleport thì Shoot, kẹt cứng isTeleporting hoặc isShooting
        //Tiện thể thì còn bug leo tường của nhân vật 
        if (currentState == States.Idle)
        {

        }
        else if (currentState == States.Walk)
        {
            Walk();
        }

        if (currentState == States.Teleport && canTeleport) //Phải có canTeleport vì chỉ Tele xong States mới chuyển từ Tele sang Walk, trong thời gian đó Coroutine được gọi liên tục theo FixedUpdate
        {
            canTeleport = false;
            StartCoroutine("Teleport");
        }

        else if (currentState == States.Shoot && canShoot)
        {
            canShoot = false;
            StartCoroutine("Shoot");
        }
    }
    
    void UpdatePath()
    {
        if (seeker.IsDone())
        {
            seeker.StartPath(transform.position, target.transform.position, OnPathComplete);
        }
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    void Walk()
    {
        Vector2 dir = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        Vector2 force = dir * speed * Time.fixedDeltaTime;
        rb.AddForce(force);
    }

    IEnumerator Teleport()
    {
        animator.SetBool("Jump", true);
        isTeleporting = true;
        currentState = States.Walk;
        yield return new WaitForSeconds(8f);
        canTeleport = true;
    }

    IEnumerator Shoot()
    {
        isShooting = true;
        animator.SetBool("Shooting", true);
        yield return new WaitForSeconds(5f);
        canShoot = true;
    }

    void SetTele()
    {
        canTeleport = true;
    }

    void CancelJumpAnimation()
    {
        Vector2 dir = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        float distance = Vector2.Distance(target.transform.position, transform.position);
        Vector2 targetPos = distance > teleBackwardRange ? (Vector2)transform.position + dir * 3f : (Vector2)transform.position - dir * 3f;
        targetPos.y += 0.05f;
        transform.position = targetPos;
        animator.SetBool("Jump", false);
        animator.SetBool("Land", true);
    }

    void CancelLandAnimation()
    {
        isTeleporting = false;
        animator.SetBool("Land", false);
    }

    void CancelShootAnimation()
    {
        isShooting = false;
        animator.SetBool("Shooting", false);
        currentState = States.Walk;
    }

    void SpawnMagicBullet()
    {
        Instantiate(magicBulletPrefabs, shootPosition.position, shootPosition.rotation);
    }

    void HandleStatesTransition(States currentState, States previousState)
    {
        if(currentState == States.Walk && previousState == States.Idle)
        {
            Invoke("SetTele", 5f);
        }
    }

    public void HandleFlip()
    {
        if (rb.linearVelocity.x < -0.01 && isFacingRight)
        {
            Flip();
        }
        else if (rb.linearVelocity.x > 0.01 && !isFacingRight)
        {
            Flip();
        }
    }

    void Flip()
    {
        transform.Rotate(0, 180f, 0);
        isFacingRight = !isFacingRight;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.DrawWireSphere(transform.position, teleRange);
        Gizmos.DrawWireSphere(transform.position, shootRange);
        Gizmos.DrawWireSphere(transform.position, teleBackwardRange);

    }
}

