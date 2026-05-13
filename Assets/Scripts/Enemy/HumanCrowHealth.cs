using UnityEngine;

public class HumanCrowHealth : EnemyHealth
{
    [SerializeField] private int currentHP;
    public GameObject keyPrefab;
    Animator animator;
    
    protected override void Awake()
    {
        base.Awake();
        hp = 300;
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
        if(keyPrefab == null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instantiate(keyPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
