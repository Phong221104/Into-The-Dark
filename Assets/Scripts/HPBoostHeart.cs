using UnityEngine;

public class HPBoostHeart : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().playerMaxHealth += 1;
            Destroy(gameObject);
        }
    }
}
