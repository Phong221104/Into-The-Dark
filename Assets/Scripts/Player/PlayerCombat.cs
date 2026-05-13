using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public int damage = 10;
    public Transform attackPoint;
    public Transform attackPointStart;
    public Transform attackPointEnd;
    public float attackRange = 0.9f;
    public LayerMask enemyLayer;

    private float comboAttack;
    private float nextAttackTime;
    private float attackTimeGap = 0.5f;

    PlayerMovement playerMovement;
    Animator animator;
    PlayerHealth playerHealth;

    [SerializeField] private int soul;
    private int maxSoul = 10;
    public SoulBar soulBar;

    public bool hasKey;
    
    private void Awake()
    {
        soul = 0;
        comboAttack = 0f;
        nextAttackTime = 0f;

        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
        playerHealth = GetComponent<PlayerHealth>();
        soulBar.SetMaxSoul(maxSoul);
    }

    void Update()
    {
        HandleAttack();
        Heal();
    }

    public void HandleAttack()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (nextAttackTime <= 0 && comboAttack <= 0)
            {
                playerMovement.canMove = false;
                nextAttackTime = attackTimeGap;
                animator.SetTrigger("Attack");
                comboAttack = 2f;
            }

            if (nextAttackTime <= 0 && comboAttack > 0)
            {
                playerMovement.canMove = false;
                nextAttackTime = attackTimeGap;
                animator.SetTrigger("ComboAttack");
                comboAttack = 0;
            }
        }
        
        nextAttackTime -= Time.deltaTime;
        comboAttack -= Time.deltaTime;

    }

    public void Attack()
    {
        Collider2D[] hit = Physics2D.OverlapAreaAll(attackPointStart.position, attackPointEnd.position, enemyLayer);
        if (hit == null) return;
        foreach (Collider2D enemies in hit)
        {
            enemies.GetComponent<EnemyHealth>().TakeDamage(damage);
            GainSoul();
        }
    }

    public void ComboAttack()
    {
        Collider2D[] hit = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);
        if(hit == null) return;
        foreach (Collider2D enemies in hit)
        {
            enemies.GetComponent<EnemyHealth>().TakeDamage(damage);
            GainSoul();
        }
    }

    public void Heal()
    {
        if (soul < 10) return;
        else if(soul == 10 && Input.GetKeyDown(KeyCode.L) && playerHealth.currentPlayerHealth < playerHealth.playerMaxHealth)
        {
            playerHealth.currentPlayerHealth += 3;
            playerHealth.currentPlayerHealth = Mathf.Clamp(playerHealth.currentPlayerHealth, 0, playerHealth.playerMaxHealth);
            soul = 0;
            soulBar.SetSoul(soul);
        }
    }

    void GainSoul()
    {
        soul++;
        soul = Mathf.Clamp(soul, 0, 10);
        soulBar.SetSoul(soul);
    }

    public void OnDrawGizmosSelected()
    {
        Vector2 center = (attackPointStart.position + attackPointEnd.position) / 2;
        Vector2 size = new Vector2(Mathf.Abs(attackPointStart.position.x - attackPointEnd.position.x), Mathf.Abs(attackPointStart.position.y - attackPointEnd.position.y));
        Gizmos.DrawWireCube(center, size);
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    void CanMoveAgain()
    {
        playerMovement.canMove = true;
    }
}
