using System;
using System.Collections;
using UnityEngine;

public abstract class EnemyHealth : MonoBehaviour
{
    protected int hp;
    public Action OnEnemyDeath;

    [SerializeField] private Material originalMat;
    [SerializeField] private Material onDamageMat;
    SpriteRenderer spriteRenderer;

    protected virtual void Awake()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int damage)
    {
        StartCoroutine(OnDamageEffect());
        hp -= damage;

        if(hp <= 0)
        {
            OnEnemyDeath?.Invoke();
            Die();
        }
    }

    protected abstract void Die();

    IEnumerator OnDamageEffect()
    {
        spriteRenderer.material = onDamageMat;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.material = originalMat;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(1, gameObject.transform);
        }
    }
}
