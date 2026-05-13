using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int playerMaxHealth = 5;
    public int currentPlayerHealth;
    public float knockBackForce = 5f;
    Rigidbody2D rb;
    PlayerMovement playerMovement;

    float immortalTime;

    public HealthBar healthBar;

    private void Awake()
    {
        currentPlayerHealth = playerMaxHealth;
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        healthBar.SetMaxHealth(playerMaxHealth);
    }

    private void Update()
    {
        currentPlayerHealth = Mathf.Clamp(currentPlayerHealth, 0, playerMaxHealth);
        immortalTime -= Time.deltaTime;
        healthBar.GetComponent<HealthBar>().SetHealth(currentPlayerHealth);
    }

    public void TakeDamage(int damage, Transform target)
    {
        if (immortalTime > 0) return;

        immortalTime = 0.7f;

        currentPlayerHealth -= damage;

        playerMovement.isKnockingBack = true;

        if (transform.position.x < target.position.x)
        {
            rb.linearVelocity = new Vector2(-knockBackForce, 7f);
        }
        else if (transform.position.x > target.position.x)
        {
            rb.linearVelocity = new Vector2(knockBackForce, 7f);
        }

        Invoke(nameof(StopKnockingBack), 0.2f);

        if (currentPlayerHealth <= 0)
        {
            Die();
        }
    }

    public void StopKnockingBack()
    {
        playerMovement.isKnockingBack = false;
    }

    public void Die()
    {
        GameOverMenu.instance.Show();
        LoadSceneForUI.instance.Hide();
        gameObject.SetActive(false);
    }
}
