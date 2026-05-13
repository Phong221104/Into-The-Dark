using UnityEngine;

public class MagicBullet : MonoBehaviour
{
    private int damage = 1;
    private float speed = 1.3f;
    public GameObject magicBulletEffect;
    Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        Invoke("DestroySelf", 5f);
    }

    public void DestroySelf()
    {
        Instantiate(magicBulletEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") || collision.CompareTag("CameraLimit")) return;
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(damage, gameObject.transform);
        }
        Instantiate(magicBulletEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
