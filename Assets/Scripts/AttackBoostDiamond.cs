using UnityEngine;

public class AttackBoostDiamond : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerCombat>().damage += 3;
            Destroy(gameObject);
        }
    }
}
