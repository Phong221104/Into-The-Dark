using System.Collections;
using Pathfinding;
using UnityEngine;

public class EvilCrownAI : MonoBehaviour
{
    public GameObject target;
    public float speed = 1600;
    bool isFacingRight = true;

    bool canShoot;
    bool canDive;
    float detectRange = 14f;
    float diveRange = 4f;
    float diveSpeed = 4f;
    float shootRange = 10f;

    private float nextWaypointDistance = 3;
    int currentWayPoint = 0;
    public bool reachedEndOfPath;


    public GameObject bulletPrefabs;
    public Transform shootPosition;

    Path path;
    Seeker seeker;
    Rigidbody2D rb;
    Animator animator;

    public enum States
    {
        Idle,
        Fly,
        Dive,
        Shoot
    };

    public States currentState;
    public States previousState;

    private void Awake()
    {
        canShoot = true;
        canDive = true;
    }

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        InvokeRepeating("UpdatePath", 0f, 0.5f);
    }

    void Update()
    {
        HandleFlip();
        if(currentState != previousState)
        {
            HandleStatesTransition(currentState, previousState);
            previousState = currentState;
        }

        float distance = Vector2.Distance(target.transform.position, transform.position);

        if(distance > detectRange)
        {
            currentState = States.Idle;
        }
        if(distance <= detectRange && distance > shootRange)
        {
            currentState = States.Fly;
        }
        if (distance <= shootRange && distance > diveRange && canShoot)
        {
            currentState = States.Shoot;
        }
        if(distance <= diveRange && canDive)
        {
            currentState = States.Dive;
        }
    }

    private void FixedUpdate()
    {
        if (path == null)
        {
            return;
        }

        if(currentWayPoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
            return;
        }
        else
        {
            reachedEndOfPath = false;
        }

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocityX));

        if(currentState == States.Idle)
        {
            rb.gravityScale = 5;
        }

        if(currentState == States.Fly)
        {
            Fly();
        }

        if(currentState == States.Shoot && canShoot)
        {
            canShoot = false;
            StartCoroutine("Shoot");
        }

        if(currentState == States.Dive && canDive)
        {
            canDive = false;
            StartCoroutine(Dive(1.2f));
        }

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWayPoint]);
        if(distance < nextWaypointDistance)
        {
            currentWayPoint++;
        }
    }

    void UpdatePath()
    {
        if (seeker.IsDone())
        {
            seeker.StartPath(rb.position, target.transform.position, OnPathComplete);
        }
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }

    void HandleStatesTransition(States current, States previous)
    {
        if(current == States.Idle && previous == States.Fly)
        {
            animator.SetBool("TransToIdle", true);
            rb.gravityScale = 5f;
        }
        if (current == States.Fly && previous == States.Idle)
        {
            animator.SetBool("TransToFly", true);
            StartCoroutine(FlyUp(-1.5f));
        }
        if(current == States.Shoot && previous == States.Fly)
        {
            speed = 0;
            StartCoroutine(FlyUp(-0.2f));
        }
        if(current == States.Fly && previous == States.Shoot)
        {

        }
        if(current == States.Dive && previous == States.Fly)
        {
            animator.SetBool("TransToDive", true);
        }
        if(current == States.Fly && previous == States.Dive)
        {
            StartCoroutine(FlyUp(-2));
        }
    }

    private void Fly()
    {
        Vector2 direction = ((Vector2)path.vectorPath[currentWayPoint] - rb.position).normalized;
        Vector2 force = direction * speed * Time.fixedDeltaTime;
        rb.AddForce(force);
    }

    IEnumerator Shoot()
    {
        animator.SetBool("Shooting", true);
        currentState = States.Fly;
        yield return new WaitForSeconds(7);
        canShoot = true;
    }

    IEnumerator Dive(float duration)
    {
        float time = 0;
        animator.SetBool("Diving", true);
        Vector2 dir = (target.transform.position - transform.position).normalized;
        while(time <= duration)
        {
            rb.MovePosition(rb.position + dir * diveSpeed * Time.fixedDeltaTime);
            time += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
        currentState = States.Fly;
        animator.SetBool("Diving", false);
        yield return new WaitForSeconds(5);
        canDive = true;
    }
    IEnumerator FlyUp(float graScale)
    {
        rb.gravityScale = graScale;
        yield return new WaitForSeconds(0.5f);
        rb.gravityScale = 0;
    }

    void TransToFly()
    {
        animator.SetBool("TransToFly", false);
    }

    void TransToIdle()
    {
        animator.SetBool("TransToIdle", false);
    }

    void TransToDive()
    {
        animator.SetBool("TransToDive", false);
    }

    void CancelShootAnimation()
    {
        speed = 1600;
        animator.SetBool("Shooting", false);
        GameObject bullet = Instantiate(bulletPrefabs, shootPosition.position, shootPosition.rotation);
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.DrawWireSphere(transform.position, shootRange);
        Gizmos.DrawWireSphere(transform.position, diveRange);
    }
}
