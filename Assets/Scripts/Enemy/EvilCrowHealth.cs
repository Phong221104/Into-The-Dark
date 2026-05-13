using UnityEngine;

public class EvilCrownHealth : EnemyHealth
{
    [SerializeField] private int currentHP;
    Animator animator;

    protected override void Awake()
    {
        base.Awake();
        hp = 250;
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        currentHP = hp;
    }

    protected override void Die()
    {
        animator.SetTrigger("Die");
        Invoke("DestroySelf", 0.5f);
    }

    private void DestroySelf()
    {
        Destroy(gameObject);
    }
}
