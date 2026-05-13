using UnityEngine;

public class Bullet : MonoBehaviour
{
    private int damage = 1;
    private float speed = 1.2f;
    public GameObject target;
    public GameObject bulletEffect;
    private bool isHoming = true;
    Vector2 lockedDir;

    Rigidbody2D rb;

    private void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        if(isHoming && Vector2.Distance(transform.position, target.transform.position) < 3)
        {
            isHoming = false;
            lockedDir = (target.transform.position - transform.position).normalized;
            Invoke("DestroySelf", 3);
        }
        Vector2 dir;

        if (isHoming)
        {
            dir = target.transform.position - transform.position;
        }
        else
        {
            dir = lockedDir;
        }
        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
    }

    public void DestroySelf()
    {
        Instantiate(bulletEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") || collision.CompareTag("CameraLimit")) return;
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(damage, gameObject.transform);
        }
        Instantiate(bulletEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
