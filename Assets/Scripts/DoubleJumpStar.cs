using UnityEngine;

public class DoubleJumpStar : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerMovement>().doubleJumpPower = true;
            Destroy(gameObject);
        }
    }

}
