using UnityEngine;

public class Key : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerCombat>().hasKey = true;
            Destroy(gameObject);
        }
    }
}
