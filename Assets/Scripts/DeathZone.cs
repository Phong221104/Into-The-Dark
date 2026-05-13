using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public GameObject callBackPoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(1, collision.transform);
            collision.transform.position = callBackPoint.transform.position;
        }
    }
}
