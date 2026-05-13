using UnityEngine;

public class KamiKazeCrowHealth : EnemyHealth
{
    [SerializeField] private int currentHP;
    Animator animator;

    protected override void Awake()
    {
        base.Awake();
        hp = 200;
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
