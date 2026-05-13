using UnityEngine;

public class ColossalHealth : EnemyHealth
{
    [SerializeField] private int currentHP;
    Animator animator;

    protected override void Awake()
    {
        base.Awake();
        hp = 450;
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        currentHP = hp;
    }

    protected override void Die()
    {
        animator.SetTrigger("Die");
        Collider2D[] colliders = gameObject.GetComponents<Collider2D>();
        foreach(Collider2D collider2d in colliders)
        {
            collider2d.enabled = false;
        }
        Invoke("DestroySelf", 4f);
    }

    public void DestroySelf()
    {
        GameVictoryMenu.instance.Show();
        Destroy(gameObject);
    }

    public int HP
    {
        get { return currentHP; }
    }
}
