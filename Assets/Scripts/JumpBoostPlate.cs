using System.Collections;
using UnityEngine;

public class JumpBoostPlate : MonoBehaviour
{
    public float jumpBoostForce = 21f;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            rb.AddForce(Vector2.up * jumpBoostForce, ForceMode2D.Impulse);
        }
    }
}
