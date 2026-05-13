using System.Collections;
using Pathfinding;
using UnityEngine;

public class KamiKazeCrowAI : MonoBehaviour
{
    public GameObject target;
    public float speed = 1600f;
    bool isFacingRight = true;
    public float nextWaypointDistance = 3f;

    public float detectRange = 12f;
    public float attackRange = 5f;
    public bool canAttack;
    public float diveSpeed = 4f;

    Path path;
    int currentWaypoint = 0;
    bool reachedEndOfPath = false;
    Rigidbody2D rb;
    Seeker seeker;
    Animator animator;

    public enum States{
        Idle,
        Fly,
        Dive
    };

    public States currentState;
    public States previousState;

    private void Awake()
    {
        canAttack = true;
    }

    void Start()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        InvokeRepeating("UpdatePath", 0f, 0.5f);

        target = GameObject.FindGameObjectWithTag("Player");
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
            currentWaypoint = 0;
        }
    }

    private void Update()
    {
        HandleFlip();
        if (currentState != previousState)
        {
            HandleStatesTransition(currentState, previousState);
            previousState = currentState;
        }
        float distance = Vector2.Distance(rb.position, target.transform.position);
        if(distance >= detectRange)
        {   
            currentState = States.Idle;
        }
        
        else if (distance <= attackRange && canAttack)
        {
            currentState = States.Dive;
        }

        else if (distance <= detectRange && distance >= attackRange)
        {
            currentState = States.Fly;
        }
    }
    void FixedUpdate()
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

        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        Vector2 force = direction * speed * Time.fixedDeltaTime;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocityX));

        if(currentState == States.Dive && canAttack)
        {
            canAttack = false;
            StartCoroutine(Attack(1.2f));
        }
        if(currentState == States.Idle)
        {
            rb.gravityScale = 5;
            return;
        }
        if(currentState == States.Fly)
        {
            rb.AddForce(force);
        }

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);
        if(distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }
    }

    void HandleStatesTransition(States currentState, States previousState)
    {
        if (currentState == States.Idle && previousState == States.Fly)
        {
            rb.gravityScale = 5;
        }
        if (currentState == States.Fly && previousState == States.Idle)
        {
            StartCoroutine(FlyUp(-1.5f));
        }
        if (currentState == States.Dive && previousState == States.Fly)
        {

        }
        if (currentState == States.Fly && previousState == States.Dive)
        {
            StartCoroutine(FlyUp(-2));
        }
    }

    IEnumerator Attack(float duration)
    {
        float time = 0;
        animator.SetBool("Diving", true);
        Vector2 dir = (target.transform.position - transform.position).normalized;
        while (time <= duration)
        {
            rb.MovePosition(rb.position + dir * diveSpeed * Time.fixedDeltaTime);
            time += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
        currentState = States.Fly;
        animator.SetBool("Diving", false);
        yield return new WaitForSeconds(5);

        canAttack = true;
    }

    IEnumerator FlyUp(float graScale)
    {
        rb.gravityScale = graScale;
        yield return new WaitForSeconds(0.5f);
        rb.gravityScale = 0;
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
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
