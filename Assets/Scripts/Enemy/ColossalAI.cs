using System.Collections;
using Pathfinding;
using UnityEngine;

public class ColossalAI : MonoBehaviour
{
    [SerializeField] private float speed = 3600;
    bool isFacingRight = true;
    bool isRaging = false;

    private float detectRange = 16f;
    private float shootRange = 8f;
    private float meleeRange = 4f;

    private bool isAttacking;
    private bool canRange;
    private bool canMelee;
    private bool canCharge;
    private int chargeStack;
    
    [SerializeField] private Transform meleeStart;
    [SerializeField] private Transform meleeEnd;
    [SerializeField] private Transform rangeStart;
    [SerializeField] private Transform rangeEnd;
    [SerializeField] private Transform chargeStart;
    [SerializeField] private Transform chargeEnd;

    int currentWaypoint = 0;
    private float nextWaypointDistance = 3;
    private bool reachedEndOfPath;

    public GameObject target;
    Transform child;

    Path path;
    Seeker seeker;
    Rigidbody2D rb;
    Animator animator;
    [SerializeField] private LayerMask playerLayer;



    enum States
    {
        Wake,
        Walk,
        MeleeAttack,
        RangeAttack,
        ChargeAttack,
        Rage
    };

    [SerializeField] private States currentState;
    [SerializeField] private States previousState;

    void Start()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        target = GameObject.FindGameObjectWithTag("Player");
        child = transform.GetChild(0);

        InvokeRepeating("UpdatePath", 0, 0.5f);
        StartCoroutine("SetWalkState");
    }

    private void Awake()
    {
        canMelee = true;
        chargeStack = 0;
        currentState = States.Wake;
    }

    void Update()
    {
        HandleFlip();
        HandleAnimation();

        if(currentState != previousState)
        {
            HandleStatesTransition(currentState, previousState);
            previousState = currentState;
        }

        float distance = Vector2.Distance(transform.position, target.transform.position);

        if(currentState == States.Wake) return;

        if(gameObject.GetComponent<ColossalHealth>().HP <= 220 && !isRaging)
        {
            isRaging = true;
            currentState = States.Rage;
        }

        if(isAttacking || currentState == States.Rage) return;

        if(distance <= detectRange && distance > shootRange)
        {
            currentState = States.Walk;
        }
        else if(distance <= shootRange && distance > meleeRange && canCharge)
        {
            currentState = States.ChargeAttack;
            return;
        }
        else if(distance <= shootRange && distance > meleeRange && canRange)
        {
            currentState = States.RangeAttack;
        }
        else if(distance <= meleeRange && canMelee)
        {
            currentState = States.MeleeAttack;
        }
    }

    private void FixedUpdate()
    {
        HandleGravity();
        if (gameObject.GetComponent<ColossalHealth>().HP <= 0) return;
        if(path == null)
        {
            return;
        }

        if(currentWaypoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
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

        if(chargeStack == 5)
        {
            canCharge = true;
            chargeStack = 0;
        }
        else if(chargeStack == 4 && isRaging)
        {
            canCharge = true;
            chargeStack = 0;
        }

        if (currentState == States.Walk)
        {
            Walk();
        }

        if(currentState == States.MeleeAttack && canMelee)
        {
            canMelee = false;
            StartCoroutine("MeleeAttack");
        }

        if(currentState == States.RangeAttack && canRange)
        {
            canRange = false;
            StartCoroutine("RangeAttack");
        }

        if(currentState == States.ChargeAttack && canCharge)
        {
            canCharge = false;
            ChargeAttack();
        }

        if(currentState == States.Rage)
        {
            Raging();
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

    IEnumerator MeleeAttack()
    {
        isAttacking = true;
        animator.SetBool("MeleeAttack", true);
        yield return new WaitForSeconds(7f);
        canMelee = true;
    }

    IEnumerator RangeAttack()
    {
        isAttacking = true;
        animator.SetBool("RangeAttack", true);
        yield return new WaitForSeconds(9.5f);
        canRange = true;
    }

    void Raging()
    {
        animator.SetBool("Rage", true);
    }

    private void ChargeAttack()
    {
        isAttacking = true;
        animator.SetBool("ChargeAttack", true);
    }

    void DealMeleeDamage()
    {
        Collider2D[] players = Physics2D.OverlapAreaAll(meleeStart.position, meleeEnd.position, playerLayer);
        if (players == null) return;
        foreach (Collider2D player in players)
        {
            player.GetComponent<PlayerHealth>().TakeDamage(1, gameObject.transform);
        }
    }

    void DealRangeDamage()
    {
        Collider2D[] players = Physics2D.OverlapAreaAll(rangeStart.position, rangeEnd.position, playerLayer);
        if (players == null) return;
        foreach (Collider2D player in players)
        {
            player.GetComponent<PlayerHealth>().TakeDamage(1, gameObject.transform);
        }
    }
    void DealChargeDamage()
    {
        Collider2D[] players = Physics2D.OverlapAreaAll(chargeStart.position, chargeEnd.position, playerLayer);
        if (players == null) return;
        foreach (Collider2D player in players)
        {
            player.GetComponent<PlayerHealth>().TakeDamage(2, gameObject.transform);
        }
    }

    void CancelMeleeAttackAnimation()
    {
        isAttacking = false;
        animator.SetBool("MeleeAttack", false);
        currentState = States.Walk;
        chargeStack++;
    }

    void CancelRangeAttackAnimation()
    {
        isAttacking = false;
        animator.SetBool("RangeAttack", false);
        currentState = States.Walk;
        chargeStack++;
    }

    void CancelChargeAttackAnimation()
    {
        isAttacking = false;
        animator.SetBool("ChargeAttack", false);
        currentState = States.Walk;
    }

    void CancelRageAnimation()
    {
        animator.SetBool("Rage", false);
        speed = 4600;
        currentState = States.Walk;
    }

    IEnumerator SetWalkState()
    {
        yield return new WaitForSeconds(1.8f);
        currentState = States.Walk;
        yield return new WaitForSeconds(5f);
        canRange = true;
    }

    private void HandleGravity()
    {
        
        if (target.transform.position.y > child.transform.position.y)
        {
            rb.gravityScale = -2.5f;
        }
        else rb.gravityScale = 0;
    }

    void HandleStatesTransition(States currentState, States previousState)
    {

    }

    void HandleAnimation()
    {
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
    }

    void HandleFlip()
    {
        if(rb.linearVelocity.x < -0.01 && isFacingRight)
        {
            Flip();
        }
        else if(rb.linearVelocity.x > 0.01 && !isFacingRight)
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
        Gizmos.DrawWireSphere(transform.position, shootRange);
        Gizmos.DrawWireSphere(transform.position, meleeRange);
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 meleeCenter = (meleeStart.position + meleeEnd.position) / 2;
        Vector2 meleeSize = new Vector2(Mathf.Abs(meleeStart.position.x - meleeEnd.position.x), Mathf.Abs(meleeStart.position.y - meleeEnd.position.y));
        Gizmos.DrawWireCube(meleeCenter, meleeSize);
        Vector2 rangeCenter = (rangeStart.position + rangeEnd.position) / 2;
        Vector2 rangeSize = new Vector2(Mathf.Abs(rangeStart.position.x - rangeEnd.position.x), Mathf.Abs(rangeStart.position.y - rangeEnd.position.y));
        Gizmos.DrawWireCube(rangeCenter, rangeSize);
        Vector2 chargeCenter = (chargeStart.position + chargeEnd.position) / 2;
        Vector2 chargeSize = new Vector2(Mathf.Abs(chargeStart.position.x - chargeEnd.position.x), Mathf.Abs(chargeStart.position.y - chargeEnd.position.y));
        Gizmos.DrawWireCube(chargeCenter, chargeSize);
    }
}
